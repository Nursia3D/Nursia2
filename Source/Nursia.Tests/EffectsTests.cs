using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.Graphics;
using Nursia.SceneGraph;
using Xunit;

namespace Nursia.Tests;

public sealed class EffectsTests
{
	[Fact]
	public void BlinnPhongEffect_DerivesFromBaseEffect()
	{
		Assert.True(typeof(BaseEffect).IsSubclassOf(typeof(Effect)));
		Assert.True(typeof(BlinnPhongEffect).IsSubclassOf(typeof(BaseEffect)));
		Assert.True(typeof(UnlitEffect).IsSubclassOf(typeof(BaseEffect)));
	}

	[Fact]
	public void BaseEffect_ExposesCameraAndWorldProperties()
	{
		Assert.Equal(typeof(Camera), typeof(BaseEffect).GetProperty(nameof(BaseEffect.Camera))!.PropertyType);
		Assert.Equal(typeof(Matrix), typeof(BaseEffect).GetProperty(nameof(BaseEffect.World))!.PropertyType);
	}

	[Fact]
	public void BaseEffect_ExposesOptionalStates()
	{
		Assert.Equal(typeof(BlendState), typeof(BaseEffect).GetProperty(nameof(BaseEffect.BlendState))!.PropertyType);
		Assert.Equal(typeof(DepthStencilState), typeof(BaseEffect).GetProperty(nameof(BaseEffect.DepthStencilState))!.PropertyType);
		Assert.Equal(typeof(RasterizerState), typeof(BaseEffect).GetProperty(nameof(BaseEffect.RasterizerState))!.PropertyType);
		Assert.Equal(typeof(SamplerState), typeof(BaseEffect).GetProperty(nameof(BaseEffect.SamplerState))!.PropertyType);
	}

	[Fact]
	public void BaseEffect_DeclaresAbstractApplyTransformParameters()
	{
		MethodInfo? method = typeof(BaseEffect).GetMethod(
			"ApplyTransformParameters",
			BindingFlags.Instance | BindingFlags.NonPublic);

		Assert.NotNull(method);
		Assert.True(method!.IsAbstract);
	}

	[Fact]
	public void MeshNodeBase_ExposesEffectProperty()
	{
		Assert.Equal(typeof(BaseEffect), typeof(MeshNodeBase).GetProperty(nameof(MeshNodeBase.Effect))!.PropertyType);
	}

	[Fact]
	public void BlinnPhongEffect_ExposesLightingProperties()
	{
		Assert.Equal(typeof(Vector4), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.DiffuseColor))!.PropertyType);
		Assert.Equal(typeof(Vector4), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.SpecularColor))!.PropertyType);
		Assert.Equal(typeof(float), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.SpecularPower))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.LightDirection))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.LightColor))!.PropertyType);
		Assert.Equal(typeof(Vector3), typeof(BlinnPhongEffect).GetProperty(nameof(BlinnPhongEffect.AmbientLightColor))!.PropertyType);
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
		Assert.Equal(typeof(Vector4), typeof(UnlitEffect).GetProperty(nameof(UnlitEffect.DiffuseColor))!.PropertyType);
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
}
