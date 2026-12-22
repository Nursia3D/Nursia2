using DigitalRiseModel;
using Microsoft.Xna.Framework;

namespace Nursia.SceneGraph;

/// <summary>
/// Attaches a scene node to a bone of a <see cref="ModelNode"/>.
/// </summary>
public sealed class BoneAttachment
{
	private readonly ModelNode _owner;
	private int _boneIndex;
	private Matrix _localTransform;

	internal BoneAttachment(ModelNode owner, SceneNode node, int boneIndex, Matrix localTransform)
	{
		_owner = owner;
		Node = node;
		_boneIndex = boneIndex;
		_localTransform = localTransform;
	}

	/// <summary>
	/// Gets the attached scene node.
	/// </summary>
	public SceneNode Node { get; }

	/// <summary>
	/// Gets or sets the index of the bone in the model's bone collection.
	/// </summary>
	/// <exception cref="ArgumentOutOfRangeException">
	/// The assigned index is outside the model's bone collection.
	/// </exception>
	public int BoneIndex
	{
		get => _boneIndex;
		set
		{
			if ((uint)value >= (uint)_owner.Instance.Model.Bones.Length)
			{
				throw new ArgumentOutOfRangeException(
					nameof(value),
					value,
					"Bone index is outside the model's bone collection.");
			}

			_boneIndex = value;
		}
	}

	/// <summary>
	/// Gets the bone this attachment follows.
	/// </summary>
	public DrModelBone Bone => _owner.Instance.Model.Bones[_boneIndex];

	/// <summary>
	/// Gets or sets the transform of the attached node relative to the bone.
	/// </summary>
	public Matrix LocalTransform
	{
		get => _localTransform;
		set => _localTransform = value;
	}

	/// <summary>
	/// Removes this attachment from its model node.
	/// </summary>
	public void Remove()
	{
		_owner.RemoveBoneAttachment(this);
	}

	internal void Apply(Matrix[] absoluteBoneTransforms)
	{
		if (!ReferenceEquals(Node.Parent, _owner))
		{
			return;
		}

		Node.LocalTransform = _localTransform * absoluteBoneTransforms[_boneIndex];
	}
}
