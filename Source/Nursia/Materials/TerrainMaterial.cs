using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.SceneGraph.Landscape;

namespace Nursia.Materials;

/// <summary>
/// Material that renders terrain with blended paint layers.
/// </summary>
public sealed class TerrainMaterial : BaseMaterial
{
	/// <inheritdoc/>
	public override MaterialFlags Flags => MaterialFlags.None;

	/// <summary>
	/// Gets or sets the splat texture whose RGBA channels determine the paint layer weights.
	/// When <see langword="null"/>, a white texture is used.
	/// </summary>
	public Texture2D? SplatTexture { get; set; }

	/// <summary>
	/// Gets the texture layers blended across the terrain. Up to
	/// <see cref="TerrainEffect.MaxLayers"/> layers are supported.
	/// </summary>
	public IList<TerrainLayer> Layers { get; } = new List<TerrainLayer>();

	internal Vector4 DebugTint { get; set; }

	/// <inheritdoc/>
	/// <exception cref="NotSupportedException">
	/// <paramref name="variant"/> is not <see cref="EffectVariant.Default"/>.
	/// </exception>
	public override BaseEffect GetEffect(EffectVariant variant)
	{
		if (variant != EffectVariant.Default)
		{
			throw new NotSupportedException(
				$"Terrain materials do not support the '{variant}' effect variant.");
		}

		return EffectCache.GetTerrain();
	}

	/// <inheritdoc/>
	/// <exception cref="InvalidOperationException">
	/// More than <see cref="TerrainEffect.MaxLayers"/> layers are configured, or a layer is
	/// <see langword="null"/>.
	/// </exception>
	public override void Apply(BaseEffect effect)
	{
		ArgumentNullException.ThrowIfNull(effect);

		if (effect is not TerrainEffect terrain)
		{
			return;
		}

		if (Layers.Count > TerrainEffect.MaxLayers)
		{
			throw new InvalidOperationException(
				$"Terrain supports at most {TerrainEffect.MaxLayers} layers.");
		}

		terrain.SplatTexture = SplatTexture;
		terrain.DebugTint = DebugTint;

		for (int i = 0; i < TerrainEffect.MaxLayers; ++i)
		{
			if (i < Layers.Count)
			{
				TerrainLayer layer = Layers[i]
					?? throw new InvalidOperationException("Terrain layers cannot be null.");
				terrain.SetLayer(i, layer.Texture, layer.Repeat, layer.BlendMask, layer.Tint);
			}
			else
			{
				Vector4 blendMask = i == 0 && Layers.Count == 0
					? new Vector4(1f, 0f, 0f, 0f)
					: Vector4.Zero;
				terrain.SetLayer(i, null, Vector2.One, blendMask, Vector4.One);
			}
		}
	}
}
