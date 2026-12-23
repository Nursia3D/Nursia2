using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;

namespace Nursia.Materials;

/// <summary>
/// Material that renders geometry without lighting.
/// </summary>
public sealed class UnlitMaterial : BaseMaterial
{
	/// <inheritdoc/>
	public override MaterialFlags Flags => MaterialFlags.None;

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

	/// <inheritdoc/>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="variant"/> is not a valid <see cref="EffectVariant"/> value.
	/// </exception>
	public override BaseEffect GetEffect(EffectVariant variant)
	{
		if (variant is < EffectVariant.Default or > EffectVariant.Instanced)
		{
			throw new ArgumentOutOfRangeException(nameof(variant));
		}

		return EffectCache.GetUnlit(variant);
	}

	/// <inheritdoc/>
	public override void Apply(BaseEffect effect)
	{
		ArgumentNullException.ThrowIfNull(effect);

		if (effect is not UnlitEffect unlit)
		{
			return;
		}

		unlit.DiffuseColor = DiffuseColor;
		unlit.DiffuseTexture = DiffuseTexture;
	}
}
