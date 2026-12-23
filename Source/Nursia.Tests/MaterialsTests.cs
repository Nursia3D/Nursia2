using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.Materials;
using Nursia.SceneGraph.Landscape;
using Nursia.SceneGraph.Water;
using Xunit;

namespace Nursia.Tests;

public sealed class MaterialsTests
{
	[Fact]
	public void IMaterial_HasExpectedMethods()
	{
		MethodInfo? getEffect = typeof(IMaterial).GetMethod(nameof(IMaterial.GetEffect));
		MethodInfo? apply = typeof(IMaterial).GetMethod(nameof(IMaterial.Apply));

		Assert.NotNull(getEffect);
		Assert.Equal(typeof(BaseEffect), getEffect!.ReturnType);
		Assert.Equal(typeof(EffectVariant), getEffect.GetParameters()[0].ParameterType);

		Assert.NotNull(apply);
		Assert.Equal(typeof(void), apply!.ReturnType);
		Assert.Equal(typeof(BaseEffect), apply.GetParameters()[0].ParameterType);
	}

	[Fact]
	public void IMaterial_HasFlagsAndOptionalStates()
	{
		PropertyInfo? flags = typeof(IMaterial).GetProperty(nameof(IMaterial.Flags));
		Assert.NotNull(flags);
		Assert.Equal(typeof(MaterialFlags), flags!.PropertyType);
		Assert.False(flags.CanWrite);
		Assert.Equal(typeof(BlendState), typeof(IMaterial).GetProperty(nameof(IMaterial.BlendState))!.PropertyType);
		Assert.Equal(
			typeof(DepthStencilState),
			typeof(IMaterial).GetProperty(nameof(IMaterial.DepthStencilState))!.PropertyType);
		Assert.Equal(
			typeof(RasterizerState),
			typeof(IMaterial).GetProperty(nameof(IMaterial.RasterizerState))!.PropertyType);
	}

	[Fact]
	public void MaterialFlags_HasExpectedValues()
	{
		Assert.True(typeof(MaterialFlags).IsDefined(typeof(FlagsAttribute), false));
		Assert.Equal(
			new[] { MaterialFlags.None, MaterialFlags.RequiresDepthBuffer, MaterialFlags.RequiresScreenBuffer },
			Enum.GetValues<MaterialFlags>());
		Assert.Equal(0, (int)MaterialFlags.None);
		Assert.Equal(
			MaterialFlags.RequiresDepthBuffer | MaterialFlags.RequiresScreenBuffer,
			MaterialFlags.RequiresScreenBuffer | MaterialFlags.RequiresDepthBuffer);
	}

	[Fact]
	public void MainMaterials_DeriveFromBaseMaterial()
	{
		Assert.True(typeof(BaseMaterial).IsAbstract);
		Assert.True(typeof(IMaterial).IsAssignableFrom(typeof(BaseMaterial)));
		Assert.True(typeof(BaseMaterial).GetProperty(nameof(BaseMaterial.Flags))!.GetMethod!.IsAbstract);
		Assert.Null(typeof(BaseMaterial).GetProperty(nameof(BaseMaterial.Flags))!.SetMethod);
		Assert.Equal(typeof(BaseMaterial), typeof(BlinnPhongMaterial).BaseType);
		Assert.Equal(typeof(BaseMaterial), typeof(UnlitMaterial).BaseType);
		Assert.Equal(typeof(BaseMaterial), typeof(TerrainMaterial).BaseType);
		Assert.Equal(typeof(BaseMaterial), typeof(WaterMaterial).BaseType);
		Assert.Equal(typeof(BaseMaterial), typeof(SkyMaterial).BaseType);
	}

	[Fact]
	public void MainMaterials_ImplementIMaterial()
	{
		Assert.True(typeof(IMaterial).IsAssignableFrom(typeof(BlinnPhongMaterial)));
		Assert.True(typeof(IMaterial).IsAssignableFrom(typeof(UnlitMaterial)));
		Assert.True(typeof(IMaterial).IsAssignableFrom(typeof(TerrainMaterial)));
		Assert.True(typeof(IMaterial).IsAssignableFrom(typeof(WaterMaterial)));
		Assert.True(typeof(IMaterial).IsAssignableFrom(typeof(SkyMaterial)));
	}

	[Fact]
	public void BlinnPhongMaterial_HasExpectedPropertiesAndDefaults()
	{
		var material = new BlinnPhongMaterial();

		Assert.Null(material.DiffuseTexture);
		Assert.Equal(Vector4.One, material.DiffuseColor);
		Assert.Equal(new Vector4(0.04f, 0.04f, 0.04f, 1f), material.SpecularColor);
		Assert.Equal(32f, material.SpecularPower);
		Assert.Equal(MaterialFlags.None, material.Flags);
		Assert.Null(material.BlendState);
		Assert.Null(material.DepthStencilState);
		Assert.Null(material.RasterizerState);
	}

	[Fact]
	public void UnlitMaterial_HasExpectedPropertiesAndDefaults()
	{
		var material = new UnlitMaterial();

		Assert.Null(material.DiffuseTexture);
		Assert.Equal(Vector4.One, material.DiffuseColor);
		Assert.Equal(MaterialFlags.None, material.Flags);
		Assert.Null(material.BlendState);
		Assert.Null(material.DepthStencilState);
		Assert.Null(material.RasterizerState);
	}

	[Fact]
	public void TerrainMaterial_HasSplatTextureAndLayers()
	{
		var material = new TerrainMaterial();

		Assert.Null(material.SplatTexture);
		Assert.NotNull(material.Layers);
		Assert.Empty(material.Layers);
		Assert.Equal(MaterialFlags.None, material.Flags);
		Assert.Null(material.BlendState);
		Assert.Null(material.DepthStencilState);
		Assert.Null(material.RasterizerState);
		Assert.Equal(
			typeof(IList<TerrainLayer>),
			typeof(TerrainMaterial).GetProperty(nameof(TerrainMaterial.Layers))!.PropertyType);
	}

	[Fact]
	public void WaterMaterial_HasExpectedDefaults()
	{
		var material = new WaterMaterial();

		Assert.NotNull(material.Settings);
		Assert.Same(BlendState.NonPremultiplied, material.BlendState);
		Assert.Equal(
			MaterialFlags.RequiresScreenBuffer | MaterialFlags.RequiresDepthBuffer,
			material.Flags);
		Assert.Null(material.DepthStencilState);
		Assert.Null(material.RasterizerState);
		Assert.Equal(0f, material.Time);
		Assert.Equal(new Vector3(0.62f, 0.78f, 0.92f), material.SkyHorizonColor);
		Assert.Equal(new Vector3(0.12f, 0.34f, 0.72f), material.SkyZenithColor);
		Assert.Equal(0.1f, material.NearPlane);
		Assert.Equal(200f, material.FarPlane);
		Assert.Equal(1f, material.EdgeFactor);
		Assert.Throws<ArgumentNullException>(() => material.Settings = null!);
	}

	[Fact]
	public void SkyMaterial_HasExpectedDefaults()
	{
		var material = new SkyMaterial();

		Assert.Equal(MaterialFlags.None, material.Flags);
		Assert.Null(material.BlendState);
		Assert.Null(material.DepthStencilState);
		Assert.Null(material.RasterizerState);
		Assert.Equal(Matrix.Identity, material.InverseViewProjection);
		Assert.Equal(Vector3.Zero, material.CameraPosition);
		Assert.Equal(Vector3.Normalize(new Vector3(0.5f, 1f, 0.4f)), material.SunDirection);
		Assert.Equal(Vector3.One, material.SunColor);
		Assert.Equal(new Vector3(0.12f, 0.34f, 0.72f), material.ZenithColor);
		Assert.Equal(new Vector3(0.62f, 0.78f, 0.92f), material.HorizonColor);
		Assert.Equal(new Vector3(0.22f, 0.26f, 0.30f), material.GroundColor);
		Assert.Equal(0.012f, material.SunSize);
		Assert.Equal(1f, material.AtmosphereStrength);
	}

	[Fact]
	public void NonVariantMaterials_RejectOtherVariants()
	{
		var terrain = new TerrainMaterial();
		var water = new WaterMaterial();
		var sky = new SkyMaterial();

		Assert.Throws<NotSupportedException>(() => terrain.GetEffect(EffectVariant.Skinned));
		Assert.Throws<NotSupportedException>(() => water.GetEffect(EffectVariant.Instanced));
		Assert.Throws<NotSupportedException>(() => sky.GetEffect(EffectVariant.Skinned));
	}

	[Fact]
	public void BlinnPhongAndUnlitMaterials_RejectInvalidVariant()
	{
		var blinnPhong = new BlinnPhongMaterial();
		var unlit = new UnlitMaterial();
		var invalid = (EffectVariant)42;

		Assert.Throws<ArgumentOutOfRangeException>(() => blinnPhong.GetEffect(invalid));
		Assert.Throws<ArgumentOutOfRangeException>(() => unlit.GetEffect(invalid));
	}

	[Fact]
	public void Materials_GetEffectWithoutGame_Throws()
	{
		var blinnPhong = new BlinnPhongMaterial();
		var unlit = new UnlitMaterial();
		var terrain = new TerrainMaterial();
		var water = new WaterMaterial();
		var sky = new SkyMaterial();

		Assert.Throws<InvalidOperationException>(() => blinnPhong.GetEffect(EffectVariant.Default));
		Assert.Throws<InvalidOperationException>(() => unlit.GetEffect(EffectVariant.Default));
		Assert.Throws<InvalidOperationException>(() => terrain.GetEffect(EffectVariant.Default));
		Assert.Throws<InvalidOperationException>(() => water.GetEffect(EffectVariant.Default));
		Assert.Throws<InvalidOperationException>(() => sky.GetEffect(EffectVariant.Default));
	}
}
