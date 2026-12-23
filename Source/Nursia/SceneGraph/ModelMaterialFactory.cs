using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Materials;

namespace Nursia.SceneGraph;

internal static class ModelMaterialFactory
{
	public static IMaterial Create(DrModelMeshPart part)
	{
		ArgumentNullException.ThrowIfNull(part);

		DrMaterial? material = part.Material;
		Vector4 diffuseColor = material?.BaseColorFactor ?? Vector4.One;
		Texture2D? diffuseTexture = material?.BaseColorTexture?.Texture;
		RasterizerState? rasterizerState = material?.DoubleSided == true
			? RasterizerState.CullNone
			: null;
		BlendState? blendState = material?.AlphaMode == DrAlphaMode.Blend
			? BlendState.AlphaBlend
			: null;

		if (material?.Unlit == true)
		{
			return new UnlitMaterial
			{
				DiffuseColor = diffuseColor,
				DiffuseTexture = diffuseTexture,
				RasterizerState = rasterizerState,
				BlendState = blendState
			};
		}

		return new BlinnPhongMaterial
		{
			DiffuseColor = diffuseColor,
			DiffuseTexture = diffuseTexture,
			RasterizerState = rasterizerState,
			BlendState = blendState
		};
	}
}
