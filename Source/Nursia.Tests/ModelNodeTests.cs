using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Graphics;
using Nursia.SceneGraph;
using Xunit;

namespace Nursia.Tests;

public sealed class ModelNodeTests
{
	private static DrModel CreateModel()
	{
		return new DrModel(new DrModelBone("Root", null));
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
	public void Effect_PropertyHasEffectType()
	{
		Assert.Equal(typeof(Effect), typeof(ModelNode).GetProperty(nameof(ModelNode.Effect))!.PropertyType);
	}

	[Fact]
	public void Render_WithNullRenderer_Throws()
	{
		var node = new ModelNode(new DrModelInstance(CreateModel()));

		Assert.Throws<ArgumentNullException>(() => node.Render(null!));
	}

	[Fact]
	public void Render_WithoutEffect_Throws()
	{
		var node = new ModelNode(new DrModelInstance(CreateModel()));
		using var renderer = new Renderer();

		Assert.Throws<InvalidOperationException>(() => node.Render(renderer));
	}
}
