using DigitalRiseModel;

namespace Nursia.SceneGraph.Primitives;

/// <summary>
/// A scene node that renders a torus lying in the XZ plane.
/// </summary>
public sealed class TorusNode : PrimitiveNodeBase
{
	private float _majorRadius;
	private float _minorRadius;
	private int _majorSlices;
	private int _minorSlices;

	/// <summary>
	/// Initializes a new instance of the <see cref="TorusNode"/> class.
	/// </summary>
	/// <param name="majorRadius">The distance from the origin to the center of the tube.</param>
	/// <param name="minorRadius">The tube radius.</param>
	/// <param name="majorSlices">The number of subdivisions around the Y axis.</param>
	/// <param name="minorSlices">The number of subdivisions around the tube.</param>
	/// <param name="cullClockwise">Whether to emit counter-clockwise front faces.</param>
	public TorusNode(
		float majorRadius,
		float minorRadius,
		int majorSlices = 40,
		int minorSlices = 20,
		bool cullClockwise = false)
		: base(cullClockwise)
	{
		_majorRadius = majorRadius;
		_minorRadius = minorRadius;
		_majorSlices = majorSlices;
		_minorSlices = minorSlices;
	}

	/// <summary>
	/// Gets or sets the distance from the origin to the center of the tube.
	/// </summary>
	public float MajorRadius
	{
		get => _majorRadius;
		set
		{
			_majorRadius = value;
			SetDirty();
		}
	}

	/// <summary>
	/// Gets or sets the tube radius.
	/// </summary>
	public float MinorRadius
	{
		get => _minorRadius;
		set
		{
			_minorRadius = value;
			SetDirty();
		}
	}

	/// <summary>
	/// Gets or sets the number of subdivisions around the Y axis.
	/// </summary>
	public int MajorSlices
	{
		get => _majorSlices;
		set
		{
			_majorSlices = value;
			SetDirty();
		}
	}

	/// <summary>
	/// Gets or sets the number of subdivisions around the tube.
	/// </summary>
	public int MinorSlices
	{
		get => _minorSlices;
		set
		{
			_minorSlices = value;
			SetDirty();
		}
	}

	/// <inheritdoc/>
	protected override DrModelMeshPart CreateMesh()
	{
		return MeshPrimitives.CreateTorus(
			Nrs.GraphicsDevice,
			_majorRadius,
			_minorRadius,
			_majorSlices,
			_minorSlices,
			CullClockwise);
	}
}
