using Microsoft.Xna.Framework;
using Nursia.SceneGraph;
using Xunit;

namespace Nursia.Tests;

public sealed class SceneNodeTests
{
	[Fact]
	public void AddChild_SetsParentAndAddsToChildren()
	{
		var parent = new SceneNode();
		var child = new SceneNode();

		parent.AddChild(child);

		Assert.Same(parent, child.Parent);
		Assert.Single(parent.Children);
		Assert.Same(child, parent.Children[0]);
	}

	[Fact]
	public void AddChild_WithNull_Throws()
	{
		var node = new SceneNode();

		Assert.Throws<ArgumentNullException>(() => node.AddChild(null!));
	}

	[Fact]
	public void AddChild_WithSelf_Throws()
	{
		var node = new SceneNode();

		Assert.Throws<InvalidOperationException>(() => node.AddChild(node));
	}

	[Fact]
	public void AddChild_WithAncestor_Throws()
	{
		var root = new SceneNode();
		var child = new SceneNode();
		root.AddChild(child);

		Assert.Throws<InvalidOperationException>(() => child.AddChild(root));
	}

	[Fact]
	public void AddChild_ToAnotherParent_ReparentsNode()
	{
		var firstParent = new SceneNode();
		var secondParent = new SceneNode();
		var child = new SceneNode();
		firstParent.AddChild(child);

		secondParent.AddChild(child);

		Assert.Same(secondParent, child.Parent);
		Assert.Empty(firstParent.Children);
		Assert.Single(secondParent.Children);
		Assert.Same(child, secondParent.Children[0]);
	}

	[Fact]
	public void RemoveChild_ClearsParentAndRemovesFromChildren()
	{
		var parent = new SceneNode();
		var child = new SceneNode();
		parent.AddChild(child);

		parent.RemoveChild(child);

		Assert.Null(child.Parent);
		Assert.Empty(parent.Children);
	}

	[Fact]
	public void RemoveChild_WithNull_Throws()
	{
		var node = new SceneNode();

		Assert.Throws<ArgumentNullException>(() => node.RemoveChild(null!));
	}

	[Fact]
	public void Flags_DefaultToNone()
	{
		var node = new SceneNode();

		Assert.Equal(SceneNodeFlags.None, node.Flags);
	}

	[Fact]
	public void Flags_CanBeSet()
	{
		var node = new SceneNode { Flags = SceneNodeFlags.Renderable };

		Assert.Equal(SceneNodeFlags.Renderable, node.Flags);
		Assert.True(node.Flags.HasFlag(SceneNodeFlags.Renderable));
	}

	[Fact]
	public void Tag_DefaultsToNullAndCanBeSet()
	{
		var node = new SceneNode();
		Assert.Null(node.Tag);

		object tag = new();
		node.Tag = tag;
		Assert.Same(tag, node.Tag);
	}

	[Fact]
	public void GlobalTransform_ForRoot_EqualsLocalTransform()
	{
		var node = new SceneNode { LocalTransform = Matrix.CreateTranslation(1f, 2f, 3f) };

		Assert.Equal(node.LocalTransform, node.GlobalTransform);
	}

	[Fact]
	public void GlobalTransform_CombinesLocalAndParentTransforms()
	{
		var parent = new SceneNode { LocalTransform = Matrix.CreateTranslation(10f, 0f, 0f) };
		var child = new SceneNode { LocalTransform = Matrix.CreateTranslation(0f, 5f, 0f) };
		parent.AddChild(child);

		Assert.Equal(new Vector3(10f, 5f, 0f), child.GlobalTransform.Translation);
	}

	[Fact]
	public void GlobalTransform_IncludesParentRotation()
	{
		var parent = new SceneNode
		{
			LocalTransform = Matrix.CreateRotationY(MathHelper.PiOver2)
		};
		var child = new SceneNode
		{
			LocalTransform = Matrix.CreateTranslation(0f, 0f, 1f)
		};
		parent.AddChild(child);

		Vector3 position = child.GlobalTransform.Translation;

		Assert.Equal(1f, position.X, 4);
		Assert.Equal(0f, position.Y, 4);
		Assert.Equal(0f, position.Z, 4);
	}

	[Fact]
	public void GlobalTransform_IsRecomputedAfterTransformOrHierarchyChanges()
	{
		var parent = new SceneNode { LocalTransform = Matrix.CreateTranslation(1f, 0f, 0f) };
		var child = new SceneNode { LocalTransform = Matrix.CreateTranslation(0f, 2f, 0f) };
		parent.AddChild(child);

		Assert.Equal(new Vector3(1f, 2f, 0f), child.GlobalTransform.Translation);

		parent.LocalTransform = Matrix.CreateTranslation(3f, 0f, 0f);
		Assert.Equal(new Vector3(3f, 2f, 0f), child.GlobalTransform.Translation);

		child.LocalTransform = Matrix.CreateTranslation(0f, 4f, 0f);
		Assert.Equal(new Vector3(3f, 4f, 0f), child.GlobalTransform.Translation);

		parent.RemoveChild(child);
		Assert.Equal(new Vector3(0f, 4f, 0f), child.GlobalTransform.Translation);
	}
}
