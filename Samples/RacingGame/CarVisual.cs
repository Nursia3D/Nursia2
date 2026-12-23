using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Nursia.Materials;
using Nursia.SceneGraph;

namespace RacingGame;

internal sealed class CarVisual : IDisposable
{
	private static readonly string[] WheelBoneNames =
	[
		"WheelFL",
		"WheelFR",
		"WheelRL",
		"WheelRR"
	];

	private readonly DrModelInstance _instance;
	private readonly ModelNode _node;
	private readonly int[] _wheelBoneIndices = new int[WheelBoneNames.Length];
	private readonly float[] _spinAngles = new float[WheelBoneNames.Length];
	private readonly Vector3[] _wheelRestPositions = new Vector3[WheelBoneNames.Length];

	public CarVisual(DrModel carModel)
	{
		ArgumentNullException.ThrowIfNull(carModel);

		_instance = new DrModelInstance(carModel);
		_node = new ModelNode(_instance);

		for (int i = 0; i < WheelBoneNames.Length; ++i)
		{
			DrModelBone bone = carModel.FindBoneByName(WheelBoneNames[i])
				?? throw new InvalidOperationException(
					$"The car model has no '{WheelBoneNames[i]}' bone.");
			_wheelBoneIndices[i] = bone.Index;
			_wheelRestPositions[i] = _instance.GetLocalTransform(bone.Index).Translation;
		}
	}

	public SceneNode Root => _node;

	public void Reset()
	{
		Array.Clear(_spinAngles);
	}

	public void SetMaterialColor(string materialName, Vector4 diffuseColor)
	{
		ArgumentNullException.ThrowIfNull(materialName);

		DrModelMesh[] meshes = _instance.Model.Meshes;
		bool found = false;

		for (int meshIndex = 0; meshIndex < meshes.Length; ++meshIndex)
		{
			DrModelMeshPart[] parts = meshes[meshIndex].MeshParts;
			for (int partIndex = 0; partIndex < parts.Length; ++partIndex)
			{
				if (!string.Equals(parts[partIndex].Material?.Name, materialName, StringComparison.Ordinal))
				{
					continue;
				}

				IMaterial material = _node.Materials[meshIndex][partIndex];
				if (material is BlinnPhongMaterial blinnPhong)
				{
					blinnPhong.DiffuseColor = diffuseColor;
				}
				else if (material is UnlitMaterial unlit)
				{
					unlit.DiffuseColor = diffuseColor;
				}
				else
				{
					throw new InvalidOperationException(
						$"Material '{materialName}' uses an unsupported material type for recoloring.");
				}

				found = true;
			}
		}

		if (!found)
		{
			throw new InvalidOperationException(
				$"The car model has no '{materialName}' material.");
		}
	}

	public void Update(PhysicsCar car, float deltaSeconds)
	{
		ArgumentNullException.ThrowIfNull(car);

		Quaternion orientation = car.Orientation;
		_node.LocalTransform = Matrix.CreateFromQuaternion(orientation)
			* Matrix.CreateTranslation(car.Position);

		float spinDelta = car.ForwardSpeed / PhysicsCar.WheelRadius * deltaSeconds;
		IReadOnlyList<WheelState> wheels = car.Wheels;

		for (int i = 0; i < _wheelBoneIndices.Length; ++i)
		{
			WheelState wheel = wheels[i];
			_spinAngles[i] = MathHelper.WrapAngle(_spinAngles[i] - spinDelta);

			float centerY = wheel.MountLocal.Y - (wheel.VisualLength - PhysicsCar.WheelRadius);
			Matrix localTransform =
				Matrix.CreateRotationX(_spinAngles[i])
				* Matrix.CreateRotationY(wheel.SteerAngle)
				* Matrix.CreateTranslation(wheel.MountLocal.X, centerY, wheel.MountLocal.Z);

			_instance.SetLocalTransform(_wheelBoneIndices[i], localTransform);
		}
	}

	public void UpdateKinematic(
		Matrix transform,
		float forwardSpeed,
		float steerAngle,
		float deltaSeconds)
	{
		_node.LocalTransform = transform;

		float spinDelta = forwardSpeed / PhysicsCar.WheelRadius * deltaSeconds;
		for (int i = 0; i < _wheelBoneIndices.Length; ++i)
		{
			_spinAngles[i] = MathHelper.WrapAngle(_spinAngles[i] - spinDelta);

			float wheelSteer = i < 2 ? steerAngle : 0f;
			Matrix localTransform =
				Matrix.CreateRotationX(_spinAngles[i])
				* Matrix.CreateRotationY(wheelSteer)
				* Matrix.CreateTranslation(_wheelRestPositions[i]);

			_instance.SetLocalTransform(_wheelBoneIndices[i], localTransform);
		}
	}

	public void Dispose()
	{
		_node.Dispose();
	}
}
