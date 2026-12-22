using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Graphics;

namespace Nursia.SceneGraph;

/// <summary>
/// A scene node that renders a <see cref="DrModelInstance"/>.
/// </summary>
public sealed class ModelNode : SceneNode
{
	/// <summary>
	/// Initializes a new instance of the <see cref="ModelNode"/> class.
	/// </summary>
	/// <param name="instance">The model instance to render.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="instance"/> is <see langword="null"/>.
	/// </exception>
	public ModelNode(DrModelInstance instance)
	{
		ArgumentNullException.ThrowIfNull(instance);

		Instance = instance;
		Flags = SceneNodeFlags.Renderable;
	}

	/// <summary>
	/// Gets the model instance rendered by this node.
	/// </summary>
	public DrModelInstance Instance { get; }

	/// <summary>
	/// Gets or sets the effect used to render this node. It must be set before rendering.
	/// Skinned models require an effect created for skinned meshes.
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

		Effect effect = Effect;
		Matrix globalTransform = GlobalTransform;
		Matrix[] absoluteBoneTransforms = Instance.AbsoluteBoneTransforms;

		foreach (DrModelMesh mesh in Instance.Model.Meshes)
		{
			foreach (DrModelMeshPart part in mesh.MeshParts)
			{
				if (part.Skin is { } skin)
				{
					Matrix[] skinTransforms = Instance.GetSkinTransforms(skin.Index);
					renderer.EnqueuePart(part, globalTransform, effect, skinTransforms);
					continue;
				}

				Matrix world = globalTransform;
				DrModelBone? parentBone = mesh.ParentBone;
				if (parentBone is not null
					&& (uint)parentBone.Index < (uint)absoluteBoneTransforms.Length)
				{
					world = absoluteBoneTransforms[parentBone.Index] * globalTransform;
				}

				renderer.EnqueuePart(part, world, effect);
			}
		}

		base.Render(renderer);
	}
}
