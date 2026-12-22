using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;

namespace Nursia.SceneGraph;

internal static class ModelEffectFactory
{
	public static BaseEffect Create(DrModelMeshPart part, bool instanced = false)
	{
		ArgumentNullException.ThrowIfNull(part);

		DrMaterial? material = part.Material;
		bool skinned = part.Skin is not null;
		if (skinned && instanced)
		{
			throw new ArgumentException("Skinned mesh parts cannot be rendered instanced.", nameof(part));
		}

		EffectVariant variant = instanced
			? EffectVariant.Instanced
			: skinned
				? EffectVariant.Skinned
				: EffectVariant.Default;

		Vector4 diffuseColor = material?.BaseColorFactor ?? Vector4.One;
		Texture2D? diffuseTexture = material?.BaseColorTexture?.Texture;

		BaseEffect effect = material?.Unlit == true
			? new UnlitEffect(variant)
			{
				DiffuseColor = diffuseColor,
				DiffuseTexture = diffuseTexture
			}
			: new BlinnPhongEffect(variant)
			{
				DiffuseColor = diffuseColor,
				DiffuseTexture = diffuseTexture
			};

		if (material?.DoubleSided == true)
		{
			effect.RasterizerState = RasterizerState.CullNone;
		}

		if (material?.AlphaMode == DrAlphaMode.Blend)
		{
			effect.BlendState = BlendState.AlphaBlend;
		}

		return effect;
	}
}
