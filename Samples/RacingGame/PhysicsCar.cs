using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuPhysics.Trees;
using BepuUtilities;
using BepuUtilities.Memory;
using Microsoft.Xna.Framework;
using Nursia.SceneGraph.Landscape;
using NVector3 = System.Numerics.Vector3;
using NQuaternion = System.Numerics.Quaternion;

namespace RacingGame;

internal readonly record struct CarInput(float Throttle, float Steer, bool Handbrake)
{
	public static CarInput Idle => new(0f, 0f, false);
}

internal struct WheelState
{
	public Vector3 MountLocal;
	public bool IsFront;
	public bool Grounded;
	public float RayLength;
	public float VisualLength;
	public Vector3 ContactPoint;
	public Vector3 Normal;
	public float SteerAngle;
}

internal sealed class PhysicsCar : IDisposable
{
	public const float WheelRadius = 0.36f;
	public const float RestLength = 0.65f;
	public const float MountHeight = -0.12f;
	public const float WheelHalfTrack = 0.88f;
	public const float WheelBaseHalf = 1.32f;

	private const float Mass = 1100f;
	private const float WheelMass = Mass * 0.25f;
	private const float MaxSpeed = 46f;
	private const float ReverseMaxSpeed = 12f;
	private const float EngineForce = 6200f;
	private const float ReverseForce = 3000f;
	private const float BrakeForce = 4600f;
	private const float MaxSteerAngle = 0.52f;
	private const float SpringStiffness = 26000f;
	private const float SpringDamping = 2600f;
	private const float MaxSpringForce = 14000f;
	private const float MaxRayLength = 1.15f;
	private const float LinearDamping = 0.1f;
	private const float AngularDamping = 1.2f;
	private const float SpawnHeight = 0.72f;
	// High enough tire grip that hard, sustained cornering can lift the inside wheels and roll.
	private const float LateralFriction = 2.0f;
	private const float LateralFrictionCoefficient = 2.0f;

	private static readonly WheelDefinition[] WheelDefinitions =
	{
		new(new NVector3(-WheelHalfTrack, MountHeight, -WheelBaseHalf), true),
		new(new NVector3(WheelHalfTrack, MountHeight, -WheelBaseHalf), true),
		new(new NVector3(-WheelHalfTrack, MountHeight, WheelBaseHalf), false),
		new(new NVector3(WheelHalfTrack, MountHeight, WheelBaseHalf), false)
	};

	private readonly Track _track;
	private readonly BufferPool _pool = new();
	private readonly Simulation _simulation;
	private readonly BodyHandle _bodyHandle;
	private readonly TypedIndex _obstacleShapeIndex;
	private readonly List<BodyHandle> _obstacleBodies = [];
	private readonly WheelState[] _wheels = new WheelState[WheelDefinitions.Length];
	private bool _disposed;

	public PhysicsCar(Track track, HeightField heightField)
	{
		ArgumentNullException.ThrowIfNull(track);
		ArgumentNullException.ThrowIfNull(heightField);

		_track = track;
		_simulation = Simulation.Create(
			_pool,
			new NarrowPhaseCallbacks(),
			new PoseIntegratorCallbacks(),
			new SolveDescription(4, 1));

		AddTerrain(heightField);

		// Keep the collider narrower than the wheel track so it does not catch the ground
		// when the body rolls over, while preserving the full-size box inertia.
		var chassisShape = new Box(1.0f, 0.5f, 3.0f);
		TypedIndex chassisShapeIndex = _simulation.Shapes.Add(chassisShape);
		// Compensate for the narrow player chassis collider so visual cars touch at contact.
		_obstacleShapeIndex = _simulation.Shapes.Add(new Box(2.72f, 0.8f, 5.3f));
		BodyInertia inertia = new Box(1.86f, 0.55f, 4.15f).ComputeInertia(Mass);
		var description = BodyDescription.CreateDynamic(
			new RigidPose(NVector3.Zero, NQuaternion.Identity),
			inertia,
			new CollidableDescription(chassisShapeIndex, 0.1f, 2f),
			new BodyActivityDescription(0.01f));
		_bodyHandle = _simulation.Bodies.Add(description);

		for (int i = 0; i < _wheels.Length; ++i)
		{
			_wheels[i].MountLocal = ToXna(WheelDefinitions[i].MountLocal);
			_wheels[i].IsFront = WheelDefinitions[i].IsFront;
			_wheels[i].Normal = Vector3.Up;
			_wheels[i].VisualLength = RestLength;
			_wheels[i].RayLength = MaxRayLength;
		}

		ResetToStart();
	}

	public Vector3 Position => ToXna(_simulation.Bodies[_bodyHandle].Pose.Position);

	public Quaternion Orientation => ToXna(_simulation.Bodies[_bodyHandle].Pose.Orientation);

	public Vector3 LinearVelocity => ToXna(_simulation.Bodies[_bodyHandle].Velocity.Linear);

	public Vector3 AngularVelocity => ToXna(_simulation.Bodies[_bodyHandle].Velocity.Angular);

	public Vector3 Forward
	{
		get
		{
			Vector3 forward = Vector3.Transform(Vector3.Forward, Orientation);
			return forward.LengthSquared() > 1e-8f ? Vector3.Normalize(forward) : Vector3.Forward;
		}
	}

	public Vector3 Up => Vector3.Transform(Vector3.Up, Orientation);

	public float ForwardSpeed
	{
		get
		{
			Vector3 forward = Forward;
			return Vector3.Dot(LinearVelocity, forward);
		}
	}

	public float Speed => LinearVelocity.Length();

	public bool IsFlipped => Up.Y < 0.15f;

	public IReadOnlyList<WheelState> Wheels => _wheels;

	public int AddObstacle(Vector3 position, Quaternion orientation)
	{
		var description = BodyDescription.CreateKinematic(
			new RigidPose(ToNVector3(position), ToNQuaternion(orientation)),
			new CollidableDescription(_obstacleShapeIndex, 0.1f, 2f),
			new BodyActivityDescription(0.01f));
		BodyHandle handle = _simulation.Bodies.Add(description);
		BodyReference body = _simulation.Bodies[handle];
		body.Awake = true;
		_obstacleBodies.Add(handle);
		return _obstacleBodies.Count - 1;
	}

	public void SetObstaclePose(
		int index,
		Vector3 position,
		Quaternion orientation,
		Vector3 linearVelocity)
	{
		if ((uint)index >= (uint)_obstacleBodies.Count)
		{
			throw new ArgumentOutOfRangeException(nameof(index));
		}

		BodyReference body = _simulation.Bodies[_obstacleBodies[index]];
		body.Pose = new RigidPose(ToNVector3(position), ToNQuaternion(orientation));
		body.Velocity = new BodyVelocity(ToNVector3(linearVelocity), NVector3.Zero);
		body.Awake = true;
	}

	public void ResetToStart()
	{
		SetOnTrack(_track.GetStartGridLocation());
	}

	public void ResetToNearestTrack()
	{
		BodyReference body = _simulation.Bodies[_bodyHandle];
		TrackLocation location = _track.Nearest(body.Pose.Position.X, body.Pose.Position.Z);
		if (location.Distance > 48f)
		{
			location = _track.GetStartGridLocation();
		}

		SetOnTrack(location);
	}

	public void Step(float dt, CarInput input)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(nameof(PhysicsCar));
		}

		BodyReference body = _simulation.Bodies[_bodyHandle];
		body.Awake = true;

		NVector3 position = body.Pose.Position;
		NQuaternion orientation = body.Pose.Orientation;
		NVector3 forward = NVector3.Transform(-NVector3.UnitZ, orientation);
		NVector3 up = NVector3.Transform(NVector3.UnitY, orientation);
		float forwardSpeed = NVector3.Dot(body.Velocity.Linear, forward);
		float speedFactor = Math.Clamp(MathF.Abs(forwardSpeed) / MaxSpeed, 0f, 1f);
		float steerAngle = Math.Clamp(
			input.Steer * MaxSteerAngle * (1f - 0.62f * speedFactor),
			-MaxSteerAngle,
			MaxSteerAngle);

		float throttle = Math.Clamp(input.Throttle, -1f, 1f);
		bool braking = throttle < 0f && forwardSpeed > 1.5f;
		float driveForce = 0f;
		if (throttle > 0f)
		{
			driveForce = throttle * EngineForce * (1f - Math.Clamp(forwardSpeed / MaxSpeed, 0f, 1f));
		}
		else if (throttle < 0f && !braking)
		{
			driveForce = throttle * ReverseForce * (1f - Math.Clamp(-forwardSpeed / ReverseMaxSpeed, 0f, 1f));
		}

		float brake = braking ? -throttle : 0f;

		body.Velocity.Linear += new NVector3(0f, -9.81f * dt, 0f);

		for (int i = 0; i < WheelDefinitions.Length; ++i)
		{
			WheelDefinition definition = WheelDefinitions[i];
			ref WheelState state = ref _wheels[i];
			state.IsFront = definition.IsFront;
			state.MountLocal = ToXna(definition.MountLocal);
			state.SteerAngle = definition.IsFront ? steerAngle : 0f;

			NVector3 mountOffset = NVector3.Transform(definition.MountLocal, orientation);
			NVector3 rayOrigin = position + mountOffset;
			NVector3 rayDirection = -up;
			var hitHandler = new WheelRayHandler();
			_simulation.RayCast(rayOrigin, rayDirection, MaxRayLength, ref hitHandler);

			if (!hitHandler.Hit)
			{
				state.Grounded = false;
				state.RayLength = MaxRayLength;
				state.VisualLength = RestLength;
				state.Normal = Vector3.Up;
				state.ContactPoint = ToXna(rayOrigin + rayDirection * RestLength);
				continue;
			}

			NVector3 normal = hitHandler.Normal;
			if (NVector3.Dot(normal, rayDirection) > 0f)
			{
				normal = -normal;
			}

			float hitDistance = Math.Clamp(hitHandler.T, 0f, MaxRayLength);
			NVector3 hitPoint = rayOrigin + rayDirection * hitDistance;
			NVector3 contactOffset = hitPoint - position;

			state.Grounded = true;
			state.RayLength = hitDistance;
			state.VisualLength = Math.Clamp(hitDistance, WheelRadius, RestLength);
			state.Normal = ToXna(normal);
			state.ContactPoint = ToXna(hitPoint);

			float compression = RestLength - hitDistance;
			if (compression <= 0f)
			{
				continue;
			}

			NVector3 pointVelocity = body.Velocity.Linear + NVector3.Cross(body.Velocity.Angular, contactOffset);
			float normalVelocity = NVector3.Dot(pointVelocity, normal);
			float springForce = SpringStiffness * compression - SpringDamping * normalVelocity;
			springForce = Math.Clamp(springForce, 0f, MaxSpringForce);
			body.ApplyImpulse(normal * (springForce * dt), contactOffset);

			NQuaternion localSteer = definition.IsFront
				? NQuaternion.CreateFromAxisAngle(NVector3.UnitY, steerAngle)
				: NQuaternion.Identity;
			NVector3 wheelForward = NVector3.Transform(NVector3.Transform(-NVector3.UnitZ, localSteer), orientation);
			NVector3 wheelRight = NVector3.Transform(NVector3.Transform(NVector3.UnitX, localSteer), orientation);
			wheelForward = NormalizeOnPlane(wheelForward, normal, forward);
			wheelRight = NormalizeOnPlane(wheelRight, normal, NVector3.Transform(NVector3.UnitX, orientation));

			float share = definition.IsFront ? 0.15f : 0.35f;
			if (driveForce != 0f)
			{
				body.ApplyImpulse(wheelForward * (driveForce * share * dt), contactOffset);
			}

			float wheelBrake = brake;
			if (input.Handbrake && !definition.IsFront)
			{
				wheelBrake = 1f;
			}

			if (wheelBrake > 0f)
			{
				pointVelocity = body.Velocity.Linear + NVector3.Cross(body.Velocity.Angular, contactOffset);
				float forwardVelocity = NVector3.Dot(pointVelocity, wheelForward);
				float magnitude = MathF.Min(
					MathF.Abs(forwardVelocity) * WheelMass,
					BrakeForce * wheelBrake * dt);
				if (magnitude > 0f)
				{
					float direction = forwardVelocity >= 0f ? 1f : -1f;
					body.ApplyImpulse(-wheelForward * (direction * magnitude), contactOffset);
				}
			}

			float lateralGripFactor = input.Handbrake && !definition.IsFront ? 0.15f : 1f;
			pointVelocity = body.Velocity.Linear + NVector3.Cross(body.Velocity.Angular, contactOffset);
			float lateralVelocity = NVector3.Dot(pointVelocity, wheelRight);
			float maxLateralImpulse =
				springForce * LateralFrictionCoefficient * lateralGripFactor * dt;
			float lateralImpulse = Math.Clamp(
				-lateralVelocity * WheelMass * LateralFriction,
				-maxLateralImpulse,
				maxLateralImpulse);
			body.ApplyImpulse(wheelRight * lateralImpulse, contactOffset);
		}

		ref BodyVelocity velocity = ref body.Velocity;
		velocity.Linear *= 1f / (1f + LinearDamping * dt);
		velocity.Angular *= 1f / (1f + AngularDamping * dt);

		_simulation.Timestep(dt);
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;
		_simulation.Dispose();
	}

	private void SetOnTrack(TrackLocation location)
	{
		BodyReference body = _simulation.Bodies[_bodyHandle];
		float yaw = Track.YawFromTangent(location.Tangent);
		NQuaternion orientation = NQuaternion.CreateFromAxisAngle(NVector3.UnitY, yaw);
		NVector3 position = new(location.Point.X, location.Point.Y + SpawnHeight, location.Point.Z);
		body.Pose = new RigidPose(position, orientation);
		body.Velocity = new BodyVelocity(default, default);
		body.Awake = true;

		for (int i = 0; i < _wheels.Length; ++i)
		{
			_wheels[i].Grounded = false;
			_wheels[i].RayLength = MaxRayLength;
			_wheels[i].VisualLength = RestLength;
			_wheels[i].Normal = Vector3.Up;
			_wheels[i].SteerAngle = 0f;
			_wheels[i].ContactPoint = Vector3.Zero;
		}
	}

	private void AddTerrain(HeightField heightField)
	{
		int columns = heightField.Columns;
		int rows = heightField.Rows;
		int cellsX = columns - 1;
		int cellsZ = rows - 1;
		int triangleCount = cellsX * cellsZ * 2;
		_pool.Take<Triangle>(triangleCount, out Buffer<Triangle> triangles);

		float halfColumns = columns * 0.5f - 0.5f;
		float halfRows = rows * 0.5f - 0.5f;
		int triangleIndex = 0;

		for (int z = 0; z < cellsZ; ++z)
		{
			for (int x = 0; x < cellsX; ++x)
			{
				NVector3 a = TerrainVertex(heightField, x, z, halfColumns, halfRows);
				NVector3 b = TerrainVertex(heightField, x + 1, z, halfColumns, halfRows);
				NVector3 c = TerrainVertex(heightField, x, z + 1, halfColumns, halfRows);
				NVector3 d = TerrainVertex(heightField, x + 1, z + 1, halfColumns, halfRows);

				triangles[triangleIndex++] = new Triangle(a, b, c);
				triangles[triangleIndex++] = new Triangle(b, d, c);
			}
		}

		var mesh = new Mesh(triangles, NVector3.One, _pool);
		TypedIndex meshShape = _simulation.Shapes.Add(mesh);
		_simulation.Statics.Add(new StaticDescription(new RigidPose(NVector3.Zero), meshShape));
	}

	private static NVector3 TerrainVertex(
		HeightField heightField,
		int column,
		int row,
		float halfColumns,
		float halfRows)
	{
		return new NVector3(
			(column - halfColumns) * Track.CellSize,
			heightField[column, row] * Track.TerrainHeightScale,
			(row - halfRows) * Track.CellSize);
	}

	private static NVector3 NormalizeOnPlane(NVector3 vector, NVector3 normal, NVector3 fallback)
	{
		vector -= normal * NVector3.Dot(vector, normal);
		float lengthSquared = vector.LengthSquared();
		if (lengthSquared > 1e-8f)
		{
			return vector / MathF.Sqrt(lengthSquared);
		}

		vector = fallback - normal * NVector3.Dot(fallback, normal);
		lengthSquared = vector.LengthSquared();
		return lengthSquared > 1e-8f ? vector / MathF.Sqrt(lengthSquared) : fallback;
	}

	private static NVector3 ToNVector3(Vector3 value) => new(value.X, value.Y, value.Z);

	private static NQuaternion ToNQuaternion(Quaternion value) =>
		new(value.X, value.Y, value.Z, value.W);

	private static Vector3 ToXna(NVector3 value) => new(value.X, value.Y, value.Z);

	private static Quaternion ToXna(NQuaternion value) => new(value.X, value.Y, value.Z, value.W);

	private readonly record struct WheelDefinition(NVector3 MountLocal, bool IsFront);

	private struct WheelRayHandler : IRayHitHandler
	{
		public bool Hit;
		public float T;
		public NVector3 Normal;

		public bool AllowTest(CollidableReference collidable) =>
			collidable.Mobility == CollidableMobility.Static;

		public bool AllowTest(CollidableReference collidable, int childIndex) => true;

		public void OnRayHit(
			in RayData ray,
			ref float maximumT,
			float t,
			in NVector3 normal,
			CollidableReference collidable,
			int childIndex)
		{
			if (t <= maximumT)
			{
				Hit = true;
				T = t;
				Normal = normal;
				maximumT = t;
			}
		}
	}

	private struct NarrowPhaseCallbacks : INarrowPhaseCallbacks
	{
		public void Initialize(Simulation simulation)
		{
		}

		public bool AllowContactGeneration(
			int workerIndex,
			CollidableReference a,
			CollidableReference b,
			ref float speculativeMargin) => true;

		public bool AllowContactGeneration(
			int workerIndex,
			CollidablePair pair,
			int childIndexA,
			int childIndexB) => true;

		public bool ConfigureContactManifold<TManifold>(
			int workerIndex,
			CollidablePair pair,
			ref TManifold manifold,
			out PairMaterialProperties pairMaterial)
			where TManifold : unmanaged, IContactManifold<TManifold>
		{
			pairMaterial = new PairMaterialProperties(0.6f, 20f, new SpringSettings(30f, 1f));
			return true;
		}

		public bool ConfigureContactManifold(
			int workerIndex,
			CollidablePair pair,
			int childIndexA,
			int childIndexB,
			ref ConvexContactManifold manifold) => true;

		public void Dispose()
		{
		}
	}

	private struct PoseIntegratorCallbacks : IPoseIntegratorCallbacks
	{
		public AngularIntegrationMode AngularIntegrationMode => AngularIntegrationMode.Nonconserving;

		public bool AllowSubstepsForUnconstrainedBodies => false;

		public bool IntegrateVelocityForKinematics => false;

		public void Initialize(Simulation simulation)
		{
		}

		public void PrepareForIntegration(float dt)
		{
		}

		public void IntegrateVelocity(
			System.Numerics.Vector<int> bodyIndices,
			Vector3Wide position,
			QuaternionWide orientation,
			BodyInertiaWide localInertia,
			System.Numerics.Vector<int> integrationMask,
			int workerIndex,
			System.Numerics.Vector<float> dt,
			ref BodyVelocityWide velocity)
		{
		}
	}
}
