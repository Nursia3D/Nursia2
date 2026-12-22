using Nursia.SceneGraph;
using Xunit;

namespace Nursia.Tests;

public sealed class SceneTests
{
	[Fact]
	public void Scene_HasDefaultRoot()
	{
		var scene = new Scene();

		Assert.NotNull(scene.Root);
	}

	[Fact]
	public void Scene_RootSetterWithNull_Throws()
	{
		var scene = new Scene();

		Assert.Throws<ArgumentNullException>(() => scene.Root = null!);
	}

	[Fact]
	public void Scene_RenderWithNullRenderer_Throws()
	{
		var scene = new Scene();

		Assert.Throws<ArgumentNullException>(() => scene.Render(null!));
	}

	[Fact]
	public void SceneNode_RenderWithNullRenderer_Throws()
	{
		var node = new SceneNode();

		Assert.Throws<ArgumentNullException>(() => node.Render(null!));
	}
}
