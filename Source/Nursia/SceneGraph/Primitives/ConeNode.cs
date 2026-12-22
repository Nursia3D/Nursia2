using DigitalRiseModel;

namespace Nursia.SceneGraph.Primitives;

/// <summary>
/// A scene node that renders a cone aligned with the Y axis.
/// </summary>
public sealed class ConeNode : PrimitiveNodeBase
{
	private float _radius;
	private float _height;
	private int _slices;

	/// <summary>
	/// Initializes a new instance of the <see cref="ConeNode"/> class.
	/// </summary>
	/// <param name="radius">The base radius.</param>
	/// <param name="height">The full height along Y.</param>
	/// <param name="slices">The number of radial subdivisions.</param>
	/// <param name="cullClockwise">Whether to emit counter-clockwise front faces.</param>
	public ConeNode(
		float radius,
		float height,
		int slices = 32,
		bool cullClockwise = false)
		: base(cullClockwise)
	{
		_radius = radius;
		_height = height;
		_slices = slices;
	}

	/// <summary>
	/// Gets or sets the base radius.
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
	/// Gets or sets the full height along Y.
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

	/// <inheritdoc/>
	protected override DrModelMeshPart CreateMesh()
	{
		return MeshPrimitives.CreateCone(Nrs.GraphicsDevice, _radius, _height, _slices, CullClockwise);
	}
}
