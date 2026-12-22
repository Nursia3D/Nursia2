using Nursia;
using Xunit;

namespace Nursia.Tests;

public sealed class NrsTests
{
	[Fact]
	public void Game_WithNull_Throws()
	{
		Assert.Throws<ArgumentNullException>(() => Nrs.Game = null!);
	}

	[Fact]
	public void Game_WhenNotSet_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => _ = Nrs.Game);
	}

	[Fact]
	public void GraphicsDevice_WhenGameNotSet_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => _ = Nrs.GraphicsDevice);
	}
}
