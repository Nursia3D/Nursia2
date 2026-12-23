using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;

namespace Nursia.Materials;

/// <summary>
/// Material that renders geometry without lighting.
/// </summary>
public sealed class UnlitMaterial : IMaterial
{
	/// <summary>
	/// Gets or sets the diffuse texture of the rendered geometry. When
	/// <see langword="null"/>, a white texture is used.
	/// </summary>
	public Texture2D? DiffuseTexture { get; set; }

	/// <summary>
	/// Gets or sets the diffuse color of the rendered geometry. It is multiplied with
	/// <see cref="DiffuseTexture"/>.
	/// </summary>
	public Vector4 DiffuseColor { get; set; } = Vector4.One;

	/// <summary>
	/// Gets or sets the optional blend state applied to effects created by this material.
	/// </summary>
	public BlendState? BlendState { get; set; }

	/// <summary>
	/// Gets or sets the optional rasterizer state applied to effects created by this material.
	/// </summary>
	public RasterizerState? RasterizerState { get; set; }

	/// <inheritdoc/>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="variant"/> is not a valid <see cref="EffectVariant"/> value.
	/// </exception>
	public BaseEffect GetEffect(EffectVariant variant)
	{
		if (variant is < EffectVariant.Default or > EffectVariant.Instanced)
		{
			throw new ArgumentOutOfRangeException(nameof(variant));
		}

		return EffectCache.GetUnlit(variant);
	}

	/// <inheritdoc/>
	public void Apply(BaseEffect effect)
	{
		ArgumentNullException.ThrowIfNull(effect);

		if (effect is not UnlitEffect unlit)
		{
			return;
		}

		unlit.DiffuseColor = DiffuseColor;
		unlit.DiffuseTexture = DiffuseTexture;
		unlit.BlendState = BlendState;
		unlit.RasterizerState = RasterizerState;
	}
}
