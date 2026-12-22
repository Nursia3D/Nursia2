using DigitalRiseModel;
using Microsoft.Xna.Framework;

namespace Nursia.SceneGraph.Primitives;

/// <summary>
/// A scene node that renders an axis-aligned box centered on the origin.
/// </summary>
public sealed class BoxNode : PrimitiveNodeBase
{
	private Vector3 _size;

	/// <summary>
	/// Initializes a new instance of the <see cref="BoxNode"/> class.
	/// </summary>
	/// <param name="size">The full extents along each axis.</param>
	/// <param name="cullClockwise">Whether to emit counter-clockwise front faces.</param>
	public BoxNode(
		Vector3 size,
		bool cullClockwise = false)
		: base(cullClockwise)
	{
		_size = size;
	}

	/// <summary>
	/// Gets or sets the full extents along each axis.
	/// </summary>
	public Vector3 Size
	{
		get => _size;
		set
		{
			_size = value;
			SetDirty();
		}
	}

	/// <inheritdoc/>
	protected override DrModelMeshPart CreateMesh()
	{
		return MeshPrimitives.CreateBox(Nrs.GraphicsDevice, _size, CullClockwise);
	}
}
