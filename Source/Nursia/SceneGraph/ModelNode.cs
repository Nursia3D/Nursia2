using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.Graphics;

namespace Nursia.SceneGraph;

/// <summary>
/// A scene node that renders a <see cref="DrModelInstance"/>.
/// </summary>
public sealed class ModelNode : SceneNode, IDisposable
{
	private readonly List<BoneAttachment> _boneAttachments = [];
	private bool _disposed;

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
		Effects = CreateEffects(instance);
		Flags = SceneNodeFlags.Renderable;
	}

	/// <summary>
	/// Gets the model instance rendered by this node.
	/// </summary>
	public DrModelInstance Instance { get; }

	/// <summary>
	/// Gets the effects used to render each mesh part, indexed by mesh then mesh part. Effects
	/// are initialized automatically from each part's <see cref="DrMaterial"/>.
	/// </summary>
	public BaseEffect[][] Effects { get; }

	/// <summary>
	/// Gets the scene nodes attached to bones of this model.
	/// </summary>
	public IReadOnlyList<BoneAttachment> BoneAttachments => _boneAttachments;

	/// <summary>
	/// Attaches a scene node to the named bone with an identity local transform.
	/// </summary>
	/// <param name="node">The scene node to attach.</param>
	/// <param name="boneName">The name of the bone to follow.</param>
	/// <returns>The created bone attachment.</returns>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="node"/> or <paramref name="boneName"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// The model has no bone with the specified name.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// The node is already attached to a bone of this model.
	/// </exception>
	public BoneAttachment AttachToBone(SceneNode node, string boneName)
	{
		return AttachToBone(node, boneName, Matrix.Identity);
	}

	/// <summary>
	/// Attaches a scene node to the named bone.
	/// </summary>
	/// <param name="node">The scene node to attach.</param>
	/// <param name="boneName">The name of the bone to follow.</param>
	/// <param name="localTransform">The transform of the attached node relative to the bone.</param>
	/// <returns>The created bone attachment.</returns>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="node"/> or <paramref name="boneName"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// The model has no bone with the specified name.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// The node is already attached to a bone of this model.
	/// </exception>
	public BoneAttachment AttachToBone(SceneNode node, string boneName, Matrix localTransform)
	{
		ArgumentNullException.ThrowIfNull(node);
		ArgumentNullException.ThrowIfNull(boneName);

		DrModelBone bone = Instance.Model.FindBoneByName(boneName)
			?? throw new ArgumentException($"The model has no bone named '{boneName}'.", nameof(boneName));

		return AttachToBone(node, bone.Index, localTransform);
	}

	/// <summary>
	/// Attaches a scene node to a bone by index with an identity local transform.
	/// </summary>
	/// <param name="node">The scene node to attach.</param>
	/// <param name="boneIndex">The index of the bone in the model's bone collection.</param>
	/// <returns>The created bone attachment.</returns>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="node"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="boneIndex"/> is outside the model's bone collection.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// The node is already attached to a bone of this model.
	/// </exception>
	public BoneAttachment AttachToBone(SceneNode node, int boneIndex)
	{
		return AttachToBone(node, boneIndex, Matrix.Identity);
	}

	/// <summary>
	/// Attaches a scene node to a bone by index. The node is added as a child of this node and
	/// its local transform is updated from the bone transform when <see cref="UpdateBoneAttachments"/>
	/// or <see cref="Render"/> is called.
	/// </summary>
	/// <param name="node">The scene node to attach.</param>
	/// <param name="boneIndex">The index of the bone in the model's bone collection.</param>
	/// <param name="localTransform">The transform of the attached node relative to the bone.</param>
	/// <returns>The created bone attachment.</returns>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="node"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="boneIndex"/> is outside the model's bone collection.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// The node is already attached to a bone of this model.
	/// </exception>
	public BoneAttachment AttachToBone(SceneNode node, int boneIndex, Matrix localTransform)
	{
		ArgumentNullException.ThrowIfNull(node);

		if ((uint)boneIndex >= (uint)Instance.Model.Bones.Length)
		{
			throw new ArgumentOutOfRangeException(
				nameof(boneIndex),
				boneIndex,
				"Bone index is outside the model's bone collection.");
		}

		foreach (BoneAttachment existing in _boneAttachments)
		{
			if (ReferenceEquals(existing.Node, node))
			{
				throw new InvalidOperationException(
					"The node is already attached to a bone of this model.");
			}
		}

		var attachment = new BoneAttachment(this, node, boneIndex, localTransform);
		_boneAttachments.Add(attachment);
		AddChild(node);
		attachment.Apply(Instance.AbsoluteBoneTransforms);
		return attachment;
	}

	/// <summary>
	/// Removes a bone attachment and detaches its node from this model node.
	/// </summary>
	/// <param name="attachment">The attachment to remove.</param>
	/// <returns><see langword="true"/> if the attachment was removed; otherwise, <see langword="false"/>.</returns>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="attachment"/> is <see langword="null"/>.
	/// </exception>
	public bool RemoveBoneAttachment(BoneAttachment attachment)
	{
		ArgumentNullException.ThrowIfNull(attachment);

		if (!_boneAttachments.Remove(attachment))
		{
			return false;
		}

		if (ReferenceEquals(attachment.Node.Parent, this))
		{
			RemoveChild(attachment.Node);
		}

		return true;
	}

	/// <summary>
	/// Updates the local transforms of all attached nodes from the current bone poses.
	/// </summary>
	public void UpdateBoneAttachments()
	{
		Matrix[] absoluteBoneTransforms = Instance.AbsoluteBoneTransforms;

		foreach (BoneAttachment attachment in _boneAttachments)
		{
			attachment.Apply(absoluteBoneTransforms);
		}
	}

	/// <summary>
	/// Disposes all effects created for this node.
	/// </summary>
	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;

		foreach (BaseEffect[] meshEffects in Effects)
		{
			foreach (BaseEffect effect in meshEffects)
			{
				effect.Dispose();
			}
		}
	}

	/// <inheritdoc/>
	public override void Render(Renderer renderer)
	{
		ArgumentNullException.ThrowIfNull(renderer);

		UpdateBoneAttachments();

		Matrix globalTransform = GlobalTransform;
		Matrix[] absoluteBoneTransforms = Instance.AbsoluteBoneTransforms;
		DrModelMesh[] meshes = Instance.Model.Meshes;

		for (int meshIndex = 0; meshIndex < meshes.Length; ++meshIndex)
		{
			DrModelMesh mesh = meshes[meshIndex];
			DrModelMeshPart[] parts = mesh.MeshParts;

			for (int partIndex = 0; partIndex < parts.Length; ++partIndex)
			{
				DrModelMeshPart part = parts[partIndex];
				BaseEffect effect = Effects[meshIndex][partIndex]
					?? throw new InvalidOperationException("The mesh part effect must be set before rendering.");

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

	private static BaseEffect[][] CreateEffects(DrModelInstance instance)
	{
		DrModelMesh[] meshes = instance.Model.Meshes;
		var effects = new BaseEffect[meshes.Length][];

		for (int meshIndex = 0; meshIndex < meshes.Length; ++meshIndex)
		{
			DrModelMeshPart[] parts = meshes[meshIndex].MeshParts;
			var meshEffects = new BaseEffect[parts.Length];

			for (int partIndex = 0; partIndex < parts.Length; ++partIndex)
			{
				meshEffects[partIndex] = CreateEffect(parts[partIndex]);
			}

			effects[meshIndex] = meshEffects;
		}

		return effects;
	}

	private static BaseEffect CreateEffect(DrModelMeshPart part)
	{
		DrMaterial? material = part.Material;
		bool skinned = part.Skin is not null;
		Vector4 diffuseColor = material?.BaseColorFactor ?? Vector4.One;
		Texture2D? diffuseTexture = material?.BaseColorTexture?.Texture;

		BaseEffect effect = material?.Unlit == true
			? new UnlitEffect(skinned)
			{
				DiffuseColor = diffuseColor,
				DiffuseTexture = diffuseTexture
			}
			: new BlinnPhongEffect(skinned)
			{
				DiffuseColor = diffuseColor,
				DiffuseTexture = diffuseTexture
			};

		if (material?.DoubleSided == true)
		{
			effect.RasterizerState = RasterizerState.CullNone;
		}

		if (material?.AlphaMode == DrAlphaMode.Blend)
		{
			effect.BlendState = BlendState.AlphaBlend;
		}

		return effect;
	}
}
