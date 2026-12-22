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
	}

	[Fact]
	public void Default_IsSingletonWithDefaultValues()
	{
		var defaultEnvironment = RenderEnvironment.Default;

		Assert.Same(defaultEnvironment, RenderEnvironment.Default);
		Assert.Equal(Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f)), defaultEnvironment.LightDirection);
		Assert.Equal(Vector3.One, defaultEnvironment.LightColor);
		Assert.Equal(new Vector3(0.35f), defaultEnvironment.AmbientLightColor);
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
}
