using Nursia.Graphics;
using Xunit;

namespace Nursia.Tests;

public sealed class RendererTests
{
	[Fact]
	public void Constructor_WithNullDevice_Throws()
	{
		Assert.Throws<ArgumentNullException>(() => new Renderer(null!));
	}
}
