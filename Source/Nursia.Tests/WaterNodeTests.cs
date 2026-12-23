using Microsoft.Xna.Framework;
using Nursia.Effects;
using Nursia.Materials;
using Nursia.SceneGraph.Water;
using Xunit;

namespace Nursia.Tests;

public sealed class WaterNodeTests
{
	[Fact]
	public void Constructor_ValidatesSize()
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => new WaterNode(0f, 10f));
		Assert.Throws<ArgumentOutOfRangeException>(() => new WaterNode(10f, -1f));
		Assert.Throws<ArgumentOutOfRangeException>(() => new WaterNode(float.NaN, 10f));
		Assert.Throws<ArgumentOutOfRangeException>(() => new WaterNode(10f, float.PositiveInfinity));
	}

	[Fact]
	public void Properties_AreExposed()
	{
		var settings = new WaterSettings();
		var node = new WaterNode(100f, 200f, settings);

		Assert.Equal(100f, node.Width);
		Assert.Equal(200f, node.Depth);
		Assert.Same(settings, node.Settings);

		var changed = new WaterSettings { WaveStrength = 0.25f };
		node.Settings = changed;
		Assert.Same(changed, node.Settings);
		node.Time = 12f;
		Assert.Equal(12f, node.Time);
		Assert.Throws<ArgumentNullException>(() => node.Settings = null!);
	}

	[Fact]
	public void Settings_HaveDefaults()
	{
		var settings = new WaterSettings();

		Assert.Equal(WaterNormalMap.Ocean, settings.NormalMap);
		Assert.Equal(new Vector3(0.85f, 0.93f, 0.97f), settings.WaterTint);
		Assert.Equal(new Vector3(0.06f, 0.25f, 0.33f), settings.WaterColor);
		Assert.Equal(1f, settings.MurkinessStart);
		Assert.Equal(8f, settings.MurkinessFactor);
		Assert.Equal(1f, settings.WaveStrength);
		Assert.Equal(128f, settings.SpecularPower);
		Assert.Equal(0.09f, settings.NormalTiling);
	}

	[Fact]
	public void Material_GetEffectWithoutGame_Throws()
	{
		var node = new WaterNode(10f, 10f);

		Assert.IsType<WaterMaterial>(node.Material);
		Assert.Throws<InvalidOperationException>(
			() => node.Material.GetEffect(EffectVariant.Default));
	}

	[Fact]
	public void Render_WithNullRenderer_Throws()
	{
		var node = new WaterNode(10f, 10f);

		Assert.Throws<ArgumentNullException>(() => node.Render(null!));
	}
}
