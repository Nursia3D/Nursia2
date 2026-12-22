using Nursia.Graphics;
using Xunit;

namespace Nursia.Tests;

public sealed class RendererTests
{
	[Fact]
	public void Constructor_WithoutGame_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => new Renderer());
	}
}
