using DigitalRiseModel;

namespace Nursia.SceneGraph.Primitives;

/// <summary>
/// A scene node that renders a UV sphere centered on the origin.
/// </summary>
public sealed class SphereNode : PrimitiveNodeBase
{
	private float _radius;
	private int _slices;
	private int _stacks;

	/// <summary>
	/// Initializes a new instance of the <see cref="SphereNode"/> class.
	/// </summary>
	/// <param name="radius">The sphere radius.</param>
	/// <param name="slices">The number of longitudinal subdivisions.</param>
	/// <param name="stacks">The number of latitudinal subdivisions.</param>
	/// <param name="cullClockwise">Whether to emit counter-clockwise front faces.</param>
	public SphereNode(
		float radius,
		int slices = 32,
		int stacks = 16,
		bool cullClockwise = false)
		: base(cullClockwise)
	{
		_radius = radius;
		_slices = slices;
		_stacks = stacks;
	}

	/// <summary>
	/// Gets or sets the sphere radius.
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
	/// Gets or sets the number of longitudinal subdivisions.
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
	/// Gets or sets the number of latitudinal subdivisions.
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
		return MeshPrimitives.CreateSphere(Nrs.GraphicsDevice, _radius, _slices, _stacks, CullClockwise);
	}
}
