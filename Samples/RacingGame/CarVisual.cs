using DigitalRiseModel;
using Microsoft.Xna.Framework;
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

	private readonly DrModel _model;
	private readonly DrModelInstance _instance;
	private readonly ModelNode _node;
	private readonly int[] _wheelBoneIndices = new int[WheelBoneNames.Length];
	private readonly float[] _spinAngles = new float[WheelBoneNames.Length];

	public CarVisual(DrModel carModel)
	{
		ArgumentNullException.ThrowIfNull(carModel);

		_model = carModel;
		_instance = new DrModelInstance(carModel);
		_node = new ModelNode(_instance);

		for (int i = 0; i < WheelBoneNames.Length; ++i)
		{
			DrModelBone bone = carModel.FindBoneByName(WheelBoneNames[i])
				?? throw new InvalidOperationException(
					$"The car model has no '{WheelBoneNames[i]}' bone.");
			_wheelBoneIndices[i] = bone.Index;
		}
	}

	public SceneNode Root => _node;

	public void Reset()
	{
		Array.Clear(_spinAngles);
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

	public void Dispose()
	{
		_node.Dispose();

		foreach (DrModelMesh mesh in _model.Meshes)
		{
			mesh.Dispose();
		}
	}
}
