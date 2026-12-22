using Microsoft.Xna.Framework;
using Nursia.Graphics;
using Xunit;

namespace Nursia.Tests;

public sealed class RenderEnvironmentTests
{
	[Fact]
	public void Defaults_AreExpected()
	{
		var environment = new RenderEnvironment();

		Assert.Equal(Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f)), environment.LightDirection);
		Assert.Equal(Vector3.One, environment.LightColor);
		Assert.Equal(new Vector3(0.35f), environment.AmbientLightColor);
		Assert.False(environment.FogEnabled);
		Assert.Equal(0f, environment.FogStart);
		Assert.Equal(1f, environment.FogEnd);
		Assert.Equal(Vector3.Zero, environment.FogColor);
		Assert.True(environment.SkyEnabled);
		Assert.Equal(new Vector3(0.12f, 0.34f, 0.72f), environment.SkyZenithColor);
		Assert.Equal(new Vector3(0.62f, 0.78f, 0.92f), environment.SkyHorizonColor);
		Assert.Equal(new Vector3(0.22f, 0.26f, 0.30f), environment.SkyGroundColor);
		Assert.Equal(0.012f, environment.SkySunSize);
		Assert.Equal(1f, environment.SkyAtmosphereStrength);
		Assert.True(environment.FxaaEnabled);
	}

	[Fact]
	public void Default_IsSingletonWithDefaultValues()
	{
		var defaultEnvironment = RenderEnvironment.Default;

		Assert.Same(defaultEnvironment, RenderEnvironment.Default);
		Assert.Equal(Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f)), defaultEnvironment.LightDirection);
		Assert.Equal(Vector3.One, defaultEnvironment.LightColor);
		Assert.Equal(new Vector3(0.35f), defaultEnvironment.AmbientLightColor);
		Assert.False(defaultEnvironment.FogEnabled);
		Assert.Equal(0f, defaultEnvironment.FogStart);
		Assert.Equal(1f, defaultEnvironment.FogEnd);
		Assert.Equal(Vector3.Zero, defaultEnvironment.FogColor);
		Assert.True(defaultEnvironment.SkyEnabled);
		Assert.Equal(new Vector3(0.12f, 0.34f, 0.72f), defaultEnvironment.SkyZenithColor);
		Assert.Equal(new Vector3(0.62f, 0.78f, 0.92f), defaultEnvironment.SkyHorizonColor);
		Assert.Equal(new Vector3(0.22f, 0.26f, 0.30f), defaultEnvironment.SkyGroundColor);
		Assert.Equal(0.012f, defaultEnvironment.SkySunSize);
		Assert.Equal(1f, defaultEnvironment.SkyAtmosphereStrength);
		Assert.True(defaultEnvironment.FxaaEnabled);
	}

	[Fact]
	public void LightDirection_IsNormalized()
	{
		var environment = new RenderEnvironment { LightDirection = new Vector3(0f, -2f, 0f) };

		Assert.Equal(new Vector3(0f, -1f, 0f), environment.LightDirection);
	}

	[Fact]
	public void LightDirectionWithZero_Throws()
	{
		var environment = new RenderEnvironment();

		Assert.Throws<ArgumentException>(() => environment.LightDirection = Vector3.Zero);
	}

	[Fact]
	public void LightProperties_CanBeSet()
	{
		var environment = new RenderEnvironment
		{
			LightColor = new Vector3(1f, 0.5f, 0.25f),
			AmbientLightColor = new Vector3(0.1f, 0.2f, 0.3f)
		};

		Assert.Equal(new Vector3(1f, 0.5f, 0.25f), environment.LightColor);
		Assert.Equal(new Vector3(0.1f, 0.2f, 0.3f), environment.AmbientLightColor);
	}

	[Fact]
	public void FogProperties_CanBeSet()
	{
		var environment = new RenderEnvironment
		{
			FogEnabled = true,
			FogStart = 10f,
			FogEnd = 50f,
			FogColor = new Vector3(0.1f, 0.2f, 0.3f)
		};

		Assert.True(environment.FogEnabled);
		Assert.Equal(10f, environment.FogStart);
		Assert.Equal(50f, environment.FogEnd);
		Assert.Equal(new Vector3(0.1f, 0.2f, 0.3f), environment.FogColor);
	}

	[Fact]
	public void FxaaEnabled_CanBeSet()
	{
		var environment = new RenderEnvironment { FxaaEnabled = false };

		Assert.False(environment.FxaaEnabled);
	}

	[Fact]
	public void SkyProperties_CanBeSet()
	{
		var environment = new RenderEnvironment
		{
			SkyEnabled = false,
			SkyZenithColor = new Vector3(0.1f, 0.2f, 0.3f),
			SkyHorizonColor = new Vector3(0.4f, 0.5f, 0.6f),
			SkyGroundColor = new Vector3(0.7f, 0.8f, 0.9f),
			SkySunSize = 0.05f,
			SkyAtmosphereStrength = 0.5f
		};

		Assert.False(environment.SkyEnabled);
		Assert.Equal(new Vector3(0.1f, 0.2f, 0.3f), environment.SkyZenithColor);
		Assert.Equal(new Vector3(0.4f, 0.5f, 0.6f), environment.SkyHorizonColor);
		Assert.Equal(new Vector3(0.7f, 0.8f, 0.9f), environment.SkyGroundColor);
		Assert.Equal(0.05f, environment.SkySunSize);
		Assert.Equal(0.5f, environment.SkyAtmosphereStrength);
	}
}
