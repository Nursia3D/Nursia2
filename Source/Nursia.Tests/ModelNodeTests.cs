using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Graphics;
using Nursia.Materials;
using Nursia.SceneGraph;
using Xunit;

namespace Nursia.Tests;

public sealed class ModelNodeTests
{
	private static DrModel CreateModel()
	{
		return new DrModel(new DrModelBone("Root", null));
	}

	private static DrModel CreateHierarchyModel()
	{
		var root = new DrModelBone("Root", null)
		{
			Transform = Matrix.CreateTranslation(1f, 0f, 0f)
		};
		var child = new DrModelBone("Child", null)
		{
			Transform = Matrix.CreateTranslation(2f, 0f, 0f)
		};
		root.Children = [child];
		return new DrModel(root);
	}

	[Fact]
	public void Constructor_WithNullInstance_Throws()
	{
		Assert.Throws<ArgumentNullException>(() => new ModelNode(null!));
	}

	[Fact]
	public void Constructor_ExposesInstanceAndRenderableFlag()
	{
		var instance = new DrModelInstance(CreateModel());
		var node = new ModelNode(instance);

		Assert.Same(instance, node.Instance);
		Assert.Equal(SceneNodeFlags.Renderable, node.Flags);
	}

	[Fact]
	public void Materials_PropertyHasExpectedType()
	{
		Assert.Equal(
			typeof(IMaterial[][]),
			typeof(ModelNode).GetProperty(nameof(ModelNode.Materials))!.PropertyType);
	}

	[Fact]
	public void Constructor_InitializesMaterialsForMeshes()
	{
		var node = new ModelNode(new DrModelInstance(CreateModel()));

		Assert.NotNull(node.Materials);
		Assert.Empty(node.Materials);
	}

	[Fact]
	public void Render_WithNullRenderer_Throws()
	{
		var node = new ModelNode(new DrModelInstance(CreateModel()));

		Assert.Throws<ArgumentNullException>(() => node.Render(null!));
	}

	[Fact]
	public void Render_WithNoMeshes_DoesNotThrow()
	{
		var node = new ModelNode(new DrModelInstance(CreateModel()));
		using var renderer = new Renderer();

		node.Render(renderer);
	}

	[Fact]
	public void Dispose_CanBeCalledRepeatedly()
	{
		var node = new ModelNode(new DrModelInstance(CreateModel()));

		node.Dispose();
		node.Dispose();
	}

	[Fact]
	public void AttachToBone_ByName_AddsChildAndAppliesTransform()
	{
		var node = new ModelNode(new DrModelInstance(CreateHierarchyModel()));
		var attached = new SceneNode();
		Matrix localTransform = Matrix.CreateTranslation(0f, 1f, 0f);

		BoneAttachment attachment = node.AttachToBone(attached, "Child", localTransform);

		Assert.Same(attachment, Assert.Single(node.BoneAttachments));
		Assert.Same(attached, attachment.Node);
		Assert.Same(node, attached.Parent);
		Assert.Equal(1, attachment.BoneIndex);
		Assert.Equal("Child", attachment.Bone.Name);
		Assert.Equal(
			localTransform * node.Instance.AbsoluteBoneTransforms[1],
			attached.LocalTransform);
	}

	[Fact]
	public void AttachToBone_ByIndex_DefaultsToIdentityTransform()
	{
		var node = new ModelNode(new DrModelInstance(CreateHierarchyModel()));
		var attached = new SceneNode();

		BoneAttachment attachment = node.AttachToBone(attached, 0);

		Assert.Same(attached, attachment.Node);
		Assert.Equal(node.Instance.AbsoluteBoneTransforms[0], attached.LocalTransform);
	}

	[Fact]
	public void AttachToBone_WithNullNode_Throws()
	{
		var node = new ModelNode(new DrModelInstance(CreateHierarchyModel()));

		Assert.Throws<ArgumentNullException>(() => node.AttachToBone(null!, "Root"));
		Assert.Throws<ArgumentNullException>(() => node.AttachToBone(null!, 0));
	}

	[Fact]
	public void AttachToBone_WithUnknownBoneName_Throws()
	{
		var node = new ModelNode(new DrModelInstance(CreateHierarchyModel()));

		Assert.Throws<ArgumentException>(
			() => node.AttachToBone(new SceneNode(), "Missing"));
	}

	[Fact]
	public void AttachToBone_WithInvalidBoneIndex_Throws()
	{
		var node = new ModelNode(new DrModelInstance(CreateHierarchyModel()));

		Assert.Throws<ArgumentOutOfRangeException>(
			() => node.AttachToBone(new SceneNode(), 2));
		Assert.Throws<ArgumentOutOfRangeException>(
			() => node.AttachToBone(new SceneNode(), -1));
	}

	[Fact]
	public void AttachToBone_SameNodeTwice_Throws()
	{
		var node = new ModelNode(new DrModelInstance(CreateHierarchyModel()));
		var attached = new SceneNode();
		node.AttachToBone(attached, "Root");

		Assert.Throws<InvalidOperationException>(() => node.AttachToBone(attached, "Child"));
	}

	[Fact]
	public void UpdateBoneAttachments_TracksBonePoseChanges()
	{
		var node = new ModelNode(new DrModelInstance(CreateHierarchyModel()));
		var attached = new SceneNode();
		Matrix localTransform = Matrix.CreateTranslation(0f, 2f, 0f);
		BoneAttachment attachment = node.AttachToBone(attached, "Child", localTransform);
		Matrix newChildTransform = Matrix.CreateTranslation(5f, 0f, 0f);

		node.Instance.SetLocalTransform(1, newChildTransform);
		node.UpdateBoneAttachments();

		Assert.Equal(
			localTransform * node.Instance.AbsoluteBoneTransforms[1],
			attached.LocalTransform);
		Assert.Equal(1, attachment.BoneIndex);
	}

	[Fact]
	public void BoneAttachment_RetargetAndTransformChangesApplyOnUpdate()
	{
		var node = new ModelNode(new DrModelInstance(CreateHierarchyModel()));
		var attached = new SceneNode();
		BoneAttachment attachment = node.AttachToBone(attached, "Child");
		Matrix localTransform = Matrix.CreateTranslation(0f, 0f, 3f);

		attachment.BoneIndex = 0;
		attachment.LocalTransform = localTransform;
		node.UpdateBoneAttachments();

		Assert.Equal(0, attachment.BoneIndex);
		Assert.Equal(
			localTransform * node.Instance.AbsoluteBoneTransforms[0],
			attached.LocalTransform);
		Assert.Throws<ArgumentOutOfRangeException>(() => attachment.BoneIndex = 2);
	}

	[Fact]
	public void RemoveBoneAttachment_RemovesNodeFromModel()
	{
		var node = new ModelNode(new DrModelInstance(CreateHierarchyModel()));
		var attached = new SceneNode();
		BoneAttachment attachment = node.AttachToBone(attached, "Root");

		bool removed = node.RemoveBoneAttachment(attachment);

		Assert.True(removed);
		Assert.Empty(node.BoneAttachments);
		Assert.Null(attached.Parent);
		Assert.False(node.RemoveBoneAttachment(attachment));
	}

	[Fact]
	public void BoneAttachment_Remove_DetachesFromModel()
	{
		var node = new ModelNode(new DrModelInstance(CreateHierarchyModel()));
		var attached = new SceneNode();
		BoneAttachment attachment = node.AttachToBone(attached, "Root");

		attachment.Remove();

		Assert.Empty(node.BoneAttachments);
		Assert.Null(attached.Parent);
	}
}
