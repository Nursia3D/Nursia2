using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Nursia.Effects;
using Nursia.Graphics;

namespace Nursia.SceneGraph;

/// <summary>
/// A scene node that renders a single mesh part at multiple transforms using hardware instancing.
/// </summary>
public sealed class InstancedMeshNode : SceneNode, IDisposable
{
	private bool _disposed;

	/// <summary>
	/// Initializes a new instance of the <see cref="InstancedMeshNode"/> class.
	/// </summary>
	/// <param name="part">The mesh part to render for every instance.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="part"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="part"/> is skinned.
	/// </exception>
	public InstancedMeshNode(DrModelMeshPart part)
	{
		ArgumentNullException.ThrowIfNull(part);

		if (part.Skin is not null)
		{
			throw new ArgumentException("Instanced mesh nodes do not support skinned mesh parts.", nameof(part));
		}

		Part = part;
		Effect = ModelEffectFactory.Create(part, instanced: true);
		Flags = SceneNodeFlags.Renderable;
	}

	/// <summary>
	/// Gets the mesh part rendered for every instance.
	/// </summary>
	public DrModelMeshPart Part { get; }

	/// <summary>
	/// Gets the instance transform matrices, relative to this node's transform.
	/// </summary>
	public List<Matrix> Instances { get; } = [];

	/// <summary>
	/// Gets the effect used to render the mesh part. It is initialized automatically from the
	/// part's <see cref="DrMaterial"/>.
	/// </summary>
	public BaseEffect Effect { get; }

	/// <summary>
	/// Disposes the effect created for this node.
	/// </summary>
	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;
		Effect.Dispose();
	}

	/// <inheritdoc/>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="renderer"/> is <see langword="null"/>.
	/// </exception>
	public override void Render(Renderer renderer)
	{
		ArgumentNullException.ThrowIfNull(renderer);

		if (Instances.Count > 0)
		{
			renderer.EnqueueInstancedPart(Part, GlobalTransform, Effect, Instances);
		}

		base.Render(renderer);
	}
}
