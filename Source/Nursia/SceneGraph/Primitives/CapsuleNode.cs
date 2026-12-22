using DigitalRiseModel;

namespace Nursia.SceneGraph.Primitives;

/// <summary>
/// A scene node that renders a capsule aligned with the Y axis.
/// </summary>
public sealed class CapsuleNode : PrimitiveNodeBase
{
	private float _radius;
	private float _height;
	private int _slices;
	private int _stacks;

	/// <summary>
	/// Initializes a new instance of the <see cref="CapsuleNode"/> class.
	/// </summary>
	/// <param name="radius">The radius of the cylinder and caps.</param>
	/// <param name="height">The total height along Y, including both caps.</param>
	/// <param name="slices">The number of radial subdivisions.</param>
	/// <param name="stacks">The number of subdivisions per hemispherical cap.</param>
	/// <param name="cullClockwise">Whether to emit counter-clockwise front faces.</param>
	public CapsuleNode(
		float radius,
		float height,
		int slices = 32,
		int stacks = 12,
		bool cullClockwise = false)
		: base(cullClockwise)
	{
		_radius = radius;
		_height = height;
		_slices = slices;
		_stacks = stacks;
	}

	/// <summary>
	/// Gets or sets the radius of the cylinder and caps.
	/// </summary>
	public float Radius
	{
		get => _radius;
		set
		{
			_radius = value;
			SetDirty();
		}
	}

	/// <summary>
	/// Gets or sets the total height along Y, including both caps.
	/// </summary>
	public float Height
	{
		get => _height;
		set
		{
			_height = value;
			SetDirty();
		}
	}

	/// <summary>
	/// Gets or sets the number of radial subdivisions.
	/// </summary>
	public int Slices
	{
		get => _slices;
		set
		{
			_slices = value;
			SetDirty();
		}
	}

	/// <summary>
	/// Gets or sets the number of subdivisions per hemispherical cap.
	/// </summary>
	public int Stacks
	{
		get => _stacks;
		set
		{
			_stacks = value;
			SetDirty();
		}
	}

	/// <inheritdoc/>
	protected override DrModelMeshPart CreateMesh()
	{
		return MeshPrimitives.CreateCapsule(
			Nrs.GraphicsDevice,
			_radius,
			_height,
			_slices,
			_stacks,
			CullClockwise);
	}
}
