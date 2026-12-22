using DigitalRiseModel;

namespace Nursia.SceneGraph;

/// <summary>
/// Base class for scene nodes backed by a DigitalRiseModel mesh part.
/// </summary>
public abstract class MeshNodeBase : SceneNode
{
	/// <summary>
	/// Initializes a new instance of the <see cref="MeshNodeBase"/> class.
	/// </summary>
	protected MeshNodeBase()
	{
		Flags = SceneNodeFlags.Renderable;
	}

	/// <summary>
	/// Gets the mesh part drawn for this node.
	/// </summary>
	public abstract DrModelMeshPart Mesh { get; }
}
