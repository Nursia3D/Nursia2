using DigitalRiseModel;

namespace Nursia.SceneGraph.Primitives;

/// <summary>
/// A scene node that renders a rectangle in the XZ plane facing +Y.
/// </summary>
public sealed class PlaneNode : PrimitiveNodeBase
{
	private float _width;
	private float _depth;
	private int _segmentsX;
	private int _segmentsZ;

	/// <summary>
	/// Initializes a new instance of the <see cref="PlaneNode"/> class.
	/// </summary>
	/// <param name="width">The size along the X axis.</param>
	/// <param name="depth">The size along the Z axis.</param>
	/// <param name="segmentsX">The number of subdivisions along X.</param>
	/// <param name="segmentsZ">The number of subdivisions along Z.</param>
	/// <param name="cullClockwise">Whether to emit counter-clockwise front faces.</param>
	public PlaneNode(
		float width,
		float depth,
		int segmentsX = 1,
		int segmentsZ = 1,
		bool cullClockwise = false)
		: base(cullClockwise)
	{
		_width = width;
		_depth = depth;
		_segmentsX = segmentsX;
		_segmentsZ = segmentsZ;
	}

	/// <summary>
	/// Gets or sets the size along the X axis.
	/// </summary>
	public float Width
	{
		get => _width;
		set
		{
			_width = value;
			SetDirty();
		}
	}

	/// <summary>
	/// Gets or sets the size along the Z axis.
	/// </summary>
	public float Depth
	{
		get => _depth;
		set
		{
			_depth = value;
			SetDirty();
		}
	}

	/// <summary>
	/// Gets or sets the number of subdivisions along X.
	/// </summary>
	public int SegmentsX
	{
		get => _segmentsX;
		set
		{
			_segmentsX = value;
			SetDirty();
		}
	}

	/// <summary>
	/// Gets or sets the number of subdivisions along Z.
	/// </summary>
	public int SegmentsZ
	{
		get => _segmentsZ;
		set
		{
			_segmentsZ = value;
			SetDirty();
		}
	}

	/// <inheritdoc/>
	protected override DrModelMeshPart CreateMesh()
	{
		return MeshPrimitives.CreatePlane(
			Nrs.GraphicsDevice,
			_width,
			_depth,
			_segmentsX,
			_segmentsZ,
			CullClockwise);
	}
}
