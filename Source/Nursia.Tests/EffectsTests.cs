using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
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
		Assert.Equal(typeof(BaseEffect), typeof(FxaaEffect).BaseType);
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
	public void Effects_ImplementInterfaces()
	{
		Assert.True(typeof(IEffectTransforms).IsAssignableFrom(typeof(BlinnPhongEffect)));
		Assert.True(typeof(IEffectTransforms2).IsAssignableFrom(typeof(BlinnPhongEffect)));
		Assert.True(typeof(IEffectDirectLight).IsAssignableFrom(typeof(BlinnPhongEffect)));
		Assert.True(typeof(IEffectFog).IsAssignableFrom(typeof(BlinnPhongEffect)));
		Assert.True(typeof(IEffectTransforms).IsAssignableFrom(typeof(UnlitEffect)));
		Assert.True(typeof(IEffectFog).IsAssignableFrom(typeof(UnlitEffect)));
		Assert.False(typeof(IEffectTransforms2).IsAssignableFrom(typeof(UnlitEffect)));
		Assert.False(typeof(IEffectDirectLight).IsAssignableFrom(typeof(UnlitEffect)));
		Assert.True(typeof(IEffectTransforms).IsAssignableFrom(typeof(TerrainEffect)));
		Assert.True(typeof(IEffectDirectLight).IsAssignableFrom(typeof(TerrainEffect)));
		Assert.True(typeof(IEffectFog).IsAssignableFrom(typeof(TerrainEffect)));
		Assert.False(typeof(IEffectTransforms2).IsAssignableFrom(typeof(TerrainEffect)));
	}

	[Fact]
	public void IEffectTransforms_HasTransformMatrices()
	{
		Assert.Equal(typeof(Matrix), typeof(IEffectTransforms).GetProperty(nameof(IEffectTransforms.World))!.PropertyType);
		Assert.Equal(typeof(Matrix), typeof(IEffectTransforms).GetProperty(nameof(IEffectTransforms.View))!.PropertyType);
		Assert.Equal(typeof(Matrix), typeof(IEffectTransforms).GetProperty(nameof(IEffectTransforms.Projection))!.PropertyType);
	}

	[Fact]
	public void IEffectTransforms2_ExtendsIEffectTransformsWithCameraPosition()
	{
		Assert.True(typeof(IEffectTransforms).IsAssignableFrom(typeof(IEffectTransforms2)));
		Assert.Equal(typeof(Vector3), typeof(IEffectTransforms2).GetProperty(nameof(IEffectTransforms2.CameraPosition))!.PropertyType);
	}

	[Fact]
	public void IEffectDirectLight_HasLightProperties()
	{
		Assert.Equal(typeof(Vector3), typeof(IEffectDirectLight).GetProperty(nameof(IEffectDirectLight.AmbientLightColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(IEffectDirectLight).GetProperty(nameof(IEffectDirectLight.LightDirection))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(IEffectDirectLight).GetProperty(nameof(IEffectDirectLight.LightColor))!.PropertyType);
	}

	[Fact]
	public void IEffectFog_HasFogProperties()
	{
		Assert.Equal(typeof(Vector3), typeof(IEffectFog).GetProperty(nameof(IEffectFog.FogColor))!.PropertyType);
		Assert.Equal(typeof(bool), typeof(IEffectFog).GetProperty(nameof(IEffectFog.FogEnabled))!.PropertyType);
		Assert.Equal(typeof(float), typeof(IEffectFog).GetProperty(nameof(IEffectFog.FogEnd))!.PropertyType);
		Assert.Equal(typeof(float), typeof(IEffectFog).GetProperty(nameof(IEffectFog.FogStart))!.PropertyType);
	}

	[Fact]
	public void IEffectScreenBuffer_HasScreenBufferProperty()
	{
		Assert.Equal(typeof(Texture2D), typeof(IEffectScreenBuffer).GetProperty(nameof(IEffectScreenBuffer.ScreenBuffer))!.PropertyType);
	}

	[Fact]
	public void IEffectDepthBuffer_HasDepthBufferProperty()
	{
		Assert.Equal(typeof(Texture2D), typeof(IEffectDepthBuffer).GetProperty(nameof(IEffectDepthBuffer.DepthBuffer))!.PropertyType);
	}

	[Fact]
	public void IEffectSkinning_HasSkinningProperties()
	{
		Assert.Equal(typeof(bool), typeof(IEffectSkinning).GetProperty(nameof(IEffectSkinning.IsSkinned))!.PropertyType);
		Assert.Equal(typeof(Matrix[]), typeof(IEffectSkinning).GetProperty(nameof(IEffectSkinning.SkinTransforms))!.PropertyType);
	}

	[Fact]
	public void BlinnPhongAndUnlit_ImplementIEffectSkinning()
	{
		Assert.True(typeof(IEffectSkinning).IsAssignableFrom(typeof(BlinnPhongEffect)));
		Assert.True(typeof(IEffectSkinning).IsAssignableFrom(typeof(UnlitEffect)));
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
	public void IEffectInstancing_HasIsInstancedProperty()
	{
		Assert.Equal(
			typeof(bool),
			typeof(IEffectInstancing).GetProperty(nameof(IEffectInstancing.IsInstanced))!.PropertyType);
	}

	[Fact]
	public void BlinnPhongAndUnlit_ImplementIEffectInstancing()
	{
		Assert.True(typeof(IEffectInstancing).IsAssignableFrom(typeof(BlinnPhongEffect)));
		Assert.True(typeof(IEffectInstancing).IsAssignableFrom(typeof(UnlitEffect)));
		Assert.Equal(
			typeof(EffectVariant),
			typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.Variant))!.PropertyType);
		Assert.Equal(
			typeof(EffectVariant),
			typeof(UnlitEffect).GetProperty(nameof(UnlitEffect.Variant))!.PropertyType);
	}

	[Fact]
	public void MeshNodeBase_ExposesEffectProperty()
	{
		Assert.Equal(typeof(BaseEffect), typeof(MeshNodeBase).GetProperty(nameof(MeshNodeBase.Effect))!.PropertyType);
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
	public void TerrainEffect_ExposesLayerApiAndInterfaces()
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
	public void WaterEffect_ExposesPropertiesAndInterfaces()
	{
		Assert.True(typeof(IEffectTransforms2).IsAssignableFrom(typeof(WaterEffect)));
		Assert.True(typeof(IEffectDirectLight).IsAssignableFrom(typeof(WaterEffect)));
		Assert.True(typeof(IEffectScreenBuffer).IsAssignableFrom(typeof(WaterEffect)));
		Assert.True(typeof(IEffectDepthBuffer).IsAssignableFrom(typeof(WaterEffect)));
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
