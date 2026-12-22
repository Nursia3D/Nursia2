using DigitalRiseModel;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Graphics;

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

	/// <summary>
	/// Gets or sets the effect used to render this node. It must be set before rendering.
	/// </summary>
	public Effect? Effect { get; set; }

	/// <inheritdoc/>
	public override void Render(Renderer renderer)
	{
		ArgumentNullException.ThrowIfNull(renderer);

		if (Effect is null)
		{
			throw new InvalidOperationException("The node effect must be set before rendering.");
		}

		renderer.EnqueuePart(Mesh, GlobalTransform, Effect);
		base.Render(renderer);
	}
}
