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

	[Fact]
	public void Constants_MaximumBones_Is72()
	{
		Assert.Equal(72, Nrs.Constants.MaximumBones);
	}

	[Fact]
	public void Debug_ShowTerrainLods_CanBeSet()
	{
		bool previous = Nrs.Debug.ShowTerrainLods;

		try
		{
			Nrs.Debug.ShowTerrainLods = true;
			Assert.True(Nrs.Debug.ShowTerrainLods);

			Nrs.Debug.ShowTerrainLods = false;
			Assert.False(Nrs.Debug.ShowTerrainLods);
		}
		finally
		{
			Nrs.Debug.ShowTerrainLods = previous;
		}
	}

	[Fact]
	public void GraphicsSettings_FxaaEnabled_CanBeSet()
	{
		bool previous = Nrs.GraphicsSettings.FxaaEnabled;

		try
		{
			Nrs.GraphicsSettings.FxaaEnabled = false;
			Assert.False(Nrs.GraphicsSettings.FxaaEnabled);

			Nrs.GraphicsSettings.FxaaEnabled = true;
			Assert.True(Nrs.GraphicsSettings.FxaaEnabled);
		}
		finally
		{
			Nrs.GraphicsSettings.FxaaEnabled = previous;
		}
	}

	[Fact]
	public void Debug_RenderOptions_CanBeSet()
	{
		bool previousWireframe = Nrs.Debug.Wireframe;
		bool previousBoundingSpheres = Nrs.Debug.ShowBoundingSpheres;

		try
		{
			Nrs.Debug.Wireframe = true;
			Nrs.Debug.ShowBoundingSpheres = true;
			Assert.True(Nrs.Debug.Wireframe);
			Assert.True(Nrs.Debug.ShowBoundingSpheres);

			Nrs.Debug.Wireframe = false;
			Nrs.Debug.ShowBoundingSpheres = false;
			Assert.False(Nrs.Debug.Wireframe);
			Assert.False(Nrs.Debug.ShowBoundingSpheres);
		}
		finally
		{
			Nrs.Debug.Wireframe = previousWireframe;
			Nrs.Debug.ShowBoundingSpheres = previousBoundingSpheres;
		}
	}
}
