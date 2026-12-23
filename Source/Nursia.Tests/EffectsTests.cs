using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.Materials;
using Nursia.SceneGraph;
using Xunit;

namespace Nursia.Tests;

public sealed class EffectsTests
{
	[Fact]
	public void Effects_DeriveFromBaseEffect()
	{
		Assert.True(typeof(BaseEffect).IsSubclassOf(typeof(Effect)));
		Assert.Equal(typeof(BaseEffect), typeof(BlinnPhongEffect).BaseType);
		Assert.Equal(typeof(BaseEffect), typeof(UnlitEffect).BaseType);
		Assert.Equal(typeof(BaseEffect), typeof(TerrainEffect).BaseType);
		Assert.Equal(typeof(BaseEffect), typeof(SkyEffect).BaseType);
		Assert.Equal(typeof(BaseEffect), typeof(WaterEffect).BaseType);
	}

	[Fact]
	public void BaseEffect_HasOptionalStates()
	{
		Assert.Equal(typeof(BlendState), typeof(BaseEffect).GetProperty(nameof(BaseEffect.BlendState))!.PropertyType);
		Assert.Equal(typeof(DepthStencilState), typeof(BaseEffect).GetProperty(nameof(BaseEffect.DepthStencilState))!.PropertyType);
		Assert.Equal(typeof(RasterizerState), typeof(BaseEffect).GetProperty(nameof(BaseEffect.RasterizerState))!.PropertyType);
	}

	[Fact]
	public void Effects_DeriveFromEffect()
	{
		Assert.True(typeof(BlinnPhongEffect).IsSubclassOf(typeof(Effect)));
		Assert.True(typeof(UnlitEffect).IsSubclassOf(typeof(Effect)));
		Assert.True(typeof(TerrainEffect).IsSubclassOf(typeof(Effect)));
		Assert.True(typeof(SkyEffect).IsSubclassOf(typeof(Effect)));
		Assert.True(typeof(WaterEffect).IsSubclassOf(typeof(Effect)));
		Assert.True(typeof(FxaaEffect).IsSubclassOf(typeof(Effect)));
	}

	[Fact]
	public void EffectParameters_HasExpectedProperties()
	{
		Assert.Equal(typeof(Matrix), typeof(EffectParameters).GetProperty(nameof(EffectParameters.View))!.PropertyType);
		Assert.Equal(typeof(Matrix), typeof(EffectParameters).GetProperty(nameof(EffectParameters.Projection))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(EffectParameters).GetProperty(nameof(EffectParameters.CameraPosition))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(EffectParameters).GetProperty(nameof(EffectParameters.LightDirection))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(EffectParameters).GetProperty(nameof(EffectParameters.LightColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(EffectParameters).GetProperty(nameof(EffectParameters.AmbientLightColor))!.PropertyType);
		Assert.Equal(typeof(bool), typeof(EffectParameters).GetProperty(nameof(EffectParameters.FogEnabled))!.PropertyType);
		Assert.Equal(typeof(float), typeof(EffectParameters).GetProperty(nameof(EffectParameters.FogStart))!.PropertyType);
		Assert.Equal(typeof(float), typeof(EffectParameters).GetProperty(nameof(EffectParameters.FogEnd))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(EffectParameters).GetProperty(nameof(EffectParameters.FogColor))!.PropertyType);
		Assert.Equal(typeof(Texture2D), typeof(EffectParameters).GetProperty(nameof(EffectParameters.ScreenBuffer))!.PropertyType);
		Assert.Equal(typeof(Texture2D), typeof(EffectParameters).GetProperty(nameof(EffectParameters.DepthBuffer))!.PropertyType);
	}

	[Fact]
	public void EffectParameters_HasExpectedDefaults()
	{
		var parameters = new EffectParameters();

		Assert.Equal(Matrix.Identity, parameters.View);
		Assert.Equal(Matrix.Identity, parameters.Projection);
		Assert.Equal(Vector3.Zero, parameters.CameraPosition);
		Assert.Equal(Vector3.One, parameters.LightColor);
		Assert.False(parameters.FogEnabled);
		Assert.Equal(0f, parameters.FogStart);
		Assert.Equal(1f, parameters.FogEnd);
		Assert.Null(parameters.ScreenBuffer);
		Assert.Null(parameters.DepthBuffer);
	}

	[Fact]
	public void InstanceParameters_HasExpectedProperties()
	{
		Assert.Equal(typeof(Matrix), typeof(InstanceParameters).GetProperty(nameof(InstanceParameters.World))!.PropertyType);
		Assert.Equal(typeof(Matrix[]), typeof(InstanceParameters).GetProperty(nameof(InstanceParameters.SkinTransforms))!.PropertyType);
	}

	[Fact]
	public void InstanceParameters_HasExpectedDefaults()
	{
		var parameters = new InstanceParameters();

		Assert.Equal(Matrix.Identity, parameters.World);
		Assert.Null(parameters.SkinTransforms);
	}

	[Fact]
	public void BaseEffect_HasAbstractParameterMethods()
	{
		MethodInfo? effectMethod = typeof(BaseEffect).GetMethod(nameof(BaseEffect.SetEffectParameters));
		MethodInfo? instanceMethod = typeof(BaseEffect).GetMethod(nameof(BaseEffect.SetInstanceParameters));

		Assert.NotNull(effectMethod);
		Assert.True(effectMethod.IsAbstract);
		Assert.Equal(typeof(void), effectMethod.ReturnType);
		Assert.Equal(typeof(EffectParameters), effectMethod.GetParameters()[0].ParameterType);

		Assert.NotNull(instanceMethod);
		Assert.True(instanceMethod.IsAbstract);
		Assert.Equal(typeof(void), instanceMethod.ReturnType);
		Assert.Equal(typeof(InstanceParameters), instanceMethod.GetParameters()[0].ParameterType);
	}

	[Fact]
	public void BaseEffect_HasVariantAndBufferFlags()
	{
		Assert.Equal(typeof(EffectVariant), typeof(BaseEffect).GetProperty(nameof(BaseEffect.Variant))!.PropertyType);
		Assert.Equal(typeof(bool), typeof(BaseEffect).GetProperty(nameof(BaseEffect.RequiresScreenBuffer))!.PropertyType);
		Assert.Equal(typeof(bool), typeof(BaseEffect).GetProperty(nameof(BaseEffect.RequiresDepthBuffer))!.PropertyType);
	}

	[Fact]
	public void BaseEffect_HasAutoIncrementingId()
	{
		PropertyInfo? property = typeof(BaseEffect).GetProperty(nameof(BaseEffect.Id));

		Assert.NotNull(property);
		Assert.Equal(typeof(int), property.PropertyType);
		Assert.False(property.CanWrite);
	}

	[Fact]
	public void SkinnedEffectResourcesAreEmbedded()
	{
		var assembly = typeof(BlinnPhongEffect).Assembly;
		string[] resources = assembly.GetManifestResourceNames();

		Assert.Contains("Resources.Effects.BlinnPhong_SKINNED.efb", resources);
		Assert.Contains("Resources.Effects.Unlit_SKINNED.efb", resources);
		Assert.Contains("Resources.Effects.Depth_SKINNED.efb", resources);
	}

	[Fact]
	public void InstancedEffectResourcesAreEmbedded()
	{
		var assembly = typeof(BlinnPhongEffect).Assembly;
		string[] resources = assembly.GetManifestResourceNames();

		Assert.Contains("Resources.Effects.BlinnPhong_INSTANCED.efb", resources);
		Assert.Contains("Resources.Effects.Unlit_INSTANCED.efb", resources);
		Assert.Contains("Resources.Effects.Depth_INSTANCED.efb", resources);
	}

	[Fact]
	public void EffectVariant_HasThreeValues()
	{
		Assert.Equal(
			new[] { EffectVariant.Default, EffectVariant.Skinned, EffectVariant.Instanced },
			Enum.GetValues<EffectVariant>());
	}

	[Fact]
	public void BlinnPhongAndUnlit_ExposeVariantProperties()
	{
		Assert.Equal(
			typeof(EffectVariant),
			typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.Variant))!.PropertyType);
		Assert.Equal(
			typeof(EffectVariant),
			typeof(UnlitEffect).GetProperty(nameof(UnlitEffect.Variant))!.PropertyType);
	}

	[Fact]
	public void MeshNodeBase_ExposesMaterialProperty()
	{
		Assert.Equal(typeof(IMaterial), typeof(MeshNodeBase).GetProperty(nameof(MeshNodeBase.Material))!.PropertyType);
	}

	[Fact]
	public void BlinnPhongEffect_ExposesLightingProperties()
	{
		Assert.Equal(typeof(Texture2D), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.DiffuseTexture))!.PropertyType);
		Assert.Equal(typeof(Vector4), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.DiffuseColor))!.PropertyType);
		Assert.Equal(typeof(Vector4), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.SpecularColor))!.PropertyType);
		Assert.Equal(typeof(float), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.SpecularPower))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.LightDirection))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.LightColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.AmbientLightColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.FogColor))!.PropertyType);
		Assert.Equal(typeof(bool), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.FogEnabled))!.PropertyType);
		Assert.Equal(typeof(float), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.FogEnd))!.PropertyType);
		Assert.Equal(typeof(float), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.FogStart))!.PropertyType);
	}

	[Fact]
	public void BlinnPhongEffect_WithoutGame_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => new BlinnPhongEffect());
	}

	[Fact]
	public void BlinnPhongEffect_ResourceIsEmbedded()
	{
		var assembly = typeof(BlinnPhongEffect).Assembly;

		Assert.Contains("Resources.Effects.BlinnPhong.efb", assembly.GetManifestResourceNames());
	}

	[Fact]
	public void UnlitEffect_ExposesDiffuseColor()
	{
		Assert.Equal(typeof(Texture2D), typeof(UnlitEffect).GetProperty(nameof(UnlitEffect.DiffuseTexture))!.PropertyType);
		Assert.Equal(typeof(Vector4), typeof(UnlitEffect).GetProperty(nameof(UnlitEffect.DiffuseColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(UnlitEffect).GetProperty(nameof(UnlitEffect.FogColor))!.PropertyType);
		Assert.Equal(typeof(bool), typeof(UnlitEffect).GetProperty(nameof(UnlitEffect.FogEnabled))!.PropertyType);
		Assert.Equal(typeof(float), typeof(UnlitEffect).GetProperty(nameof(UnlitEffect.FogEnd))!.PropertyType);
		Assert.Equal(typeof(float), typeof(UnlitEffect).GetProperty(nameof(UnlitEffect.FogStart))!.PropertyType);
	}

	[Fact]
	public void UnlitEffect_WithoutGame_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => new UnlitEffect());
	}

	[Fact]
	public void UnlitEffect_ResourceIsEmbedded()
	{
		var assembly = typeof(UnlitEffect).Assembly;

		Assert.Contains("Resources.Effects.Unlit.efb", assembly.GetManifestResourceNames());
	}

	[Fact]
	public void TerrainEffect_ExposesLayerApi()
	{
		Assert.Equal(4, TerrainEffect.MaxLayers);
		Assert.NotNull(typeof(TerrainEffect).GetMethod(nameof(TerrainEffect.SetLayer)));
		Assert.Equal(typeof(Texture2D), typeof(TerrainEffect).GetProperty(nameof(TerrainEffect.SplatTexture))!.PropertyType);
		Assert.Equal(typeof(Matrix), typeof(TerrainEffect).GetProperty(nameof(TerrainEffect.World))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(TerrainEffect).GetProperty(nameof(TerrainEffect.LightDirection))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(TerrainEffect).GetProperty(nameof(TerrainEffect.FogColor))!.PropertyType);
	}

	[Fact]
	public void TerrainEffect_WithoutGame_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => new TerrainEffect());
	}

	[Fact]
	public void TerrainEffect_ResourceIsEmbedded()
	{
		var assembly = typeof(TerrainEffect).Assembly;

		Assert.Contains("Resources.Effects.Terrain.efb", assembly.GetManifestResourceNames());
	}

	[Fact]
	public void SkyEffect_ExposesSkyProperties()
	{
		Assert.Equal(typeof(Matrix), typeof(SkyEffect).GetProperty(nameof(SkyEffect.InverseViewProjection))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(SkyEffect).GetProperty(nameof(SkyEffect.CameraPosition))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(SkyEffect).GetProperty(nameof(SkyEffect.SunDirection))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(SkyEffect).GetProperty(nameof(SkyEffect.SunColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(SkyEffect).GetProperty(nameof(SkyEffect.ZenithColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(SkyEffect).GetProperty(nameof(SkyEffect.HorizonColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(SkyEffect).GetProperty(nameof(SkyEffect.GroundColor))!.PropertyType);
		Assert.Equal(typeof(float), typeof(SkyEffect).GetProperty(nameof(SkyEffect.SunSize))!.PropertyType);
		Assert.Equal(typeof(float), typeof(SkyEffect).GetProperty(nameof(SkyEffect.AtmosphereStrength))!.PropertyType);
	}

	[Fact]
	public void SkyEffect_WithoutGame_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => new SkyEffect());
	}

	[Fact]
	public void SkyEffect_ResourceIsEmbedded()
	{
		var assembly = typeof(SkyEffect).Assembly;

		Assert.Contains("Resources.Effects.Sky.efb", assembly.GetManifestResourceNames());
	}

	[Fact]
	public void WaterEffect_ExposesPropertiesAndBufferRequirements()
	{
		Assert.Equal(typeof(Matrix), typeof(WaterEffect).GetProperty(nameof(WaterEffect.World))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(WaterEffect).GetProperty(nameof(WaterEffect.CameraPosition))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(WaterEffect).GetProperty(nameof(WaterEffect.LightDirection))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(WaterEffect).GetProperty(nameof(WaterEffect.LightColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(WaterEffect).GetProperty(nameof(WaterEffect.SkyHorizonColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(WaterEffect).GetProperty(nameof(WaterEffect.SkyZenithColor))!.PropertyType);
		Assert.Equal(typeof(float), typeof(WaterEffect).GetProperty(nameof(WaterEffect.Time))!.PropertyType);
		Assert.Equal(typeof(float), typeof(WaterEffect).GetProperty(nameof(WaterEffect.EdgeFactor))!.PropertyType);
		Assert.Equal(typeof(float), typeof(WaterEffect).GetProperty(nameof(WaterEffect.NearPlane))!.PropertyType);
		Assert.Equal(typeof(float), typeof(WaterEffect).GetProperty(nameof(WaterEffect.FarPlane))!.PropertyType);
		Assert.Equal(typeof(Texture2D), typeof(WaterEffect).GetProperty(nameof(WaterEffect.ScreenBuffer))!.PropertyType);
		Assert.Equal(typeof(Texture2D), typeof(WaterEffect).GetProperty(nameof(WaterEffect.DepthBuffer))!.PropertyType);
		Assert.NotNull(typeof(WaterEffect).GetProperty(nameof(WaterEffect.RequiresScreenBuffer)));
		Assert.NotNull(typeof(WaterEffect).GetProperty(nameof(WaterEffect.RequiresDepthBuffer)));
	}

	[Fact]
	public void WaterEffect_WithoutGame_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => new WaterEffect());
	}

	[Fact]
	public void WaterEffect_ResourcesAreEmbedded()
	{
		var assembly = typeof(WaterEffect).Assembly;
		string[] resources = assembly.GetManifestResourceNames();

		Assert.Contains("Resources.Effects.Water.efb", resources);
		Assert.Contains("Resources.Effects.Depth.efb", resources);
		Assert.Contains("Resources.Effects.DepthView.efb", resources);
		Assert.Contains("Resources.Effects.Blit.efb", resources);
		Assert.Contains("Resources.Effects.Fxaa.efb", resources);
		Assert.Contains("Resources.Textures.water_lake_normal.png", resources);
		Assert.Contains("Resources.Textures.water_ocean_normal.png", resources);
	}

	[Fact]
	public void FxaaEffect_ExposesProperties()
	{
		Assert.Equal(typeof(Texture2D), typeof(FxaaEffect).GetProperty(nameof(FxaaEffect.SourceTexture))!.PropertyType);
		Assert.Equal(typeof(Vector2), typeof(FxaaEffect).GetProperty(nameof(FxaaEffect.InverseResolution))!.PropertyType);
	}

	[Fact]
	public void FxaaEffect_WithoutGame_Throws()
	{
		Assert.Throws<InvalidOperationException>(() => new FxaaEffect());
	}
}
