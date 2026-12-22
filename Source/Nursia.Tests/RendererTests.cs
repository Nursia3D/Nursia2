using Nursia.Graphics;
using Xunit;

namespace Nursia.Tests;

public sealed class RendererTests
{
	[Fact]
	public void Begin_WithNullCamera_Throws()
	{
		using var renderer = new Renderer();

		Assert.Throws<ArgumentNullException>(() => renderer.Begin(null!, new RenderEnvironment()));
	}

	[Fact]
	public void Begin_WithNullEnvironment_Throws()
	{
		using var renderer = new Renderer();

		Assert.Throws<ArgumentNullException>(() => renderer.Begin(new Camera(), null!));
	}
}
