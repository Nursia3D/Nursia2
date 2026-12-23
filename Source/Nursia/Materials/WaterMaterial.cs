using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.SceneGraph.Water;

namespace Nursia.Materials;

/// <summary>
/// Material that renders animated water surfaces.
/// </summary>
public sealed class WaterMaterial : BaseMaterial
{
	private WaterSettings _settings = new();

	/// <inheritdoc/>
	public override MaterialFlags Flags =>
		MaterialFlags.RequiresScreenBuffer | MaterialFlags.RequiresDepthBuffer;

	/// <summary>
	/// Initializes a new instance of the <see cref="WaterMaterial"/> class.
	/// </summary>
	public WaterMaterial()
	{
		BlendState = BlendState.NonPremultiplied;
	}

	/// <summary>
	/// Gets or sets the water appearance settings.
	/// </summary>
	/// <exception cref="ArgumentNullException">
	/// The assigned value is <see langword="null"/>.
	/// </exception>
	public WaterSettings Settings
	{
		get => _settings;
		set
		{
			ArgumentNullException.ThrowIfNull(value);
			_settings = value;
		}
	}

	/// <summary>
	/// Gets or sets the elapsed animation time in seconds.
	/// </summary>
	public float Time { get; set; }

	/// <summary>
	/// Gets or sets the sky color at the horizon.
	/// </summary>
	public Vector3 SkyHorizonColor { get; set; } = new(0.62f, 0.78f, 0.92f);

	/// <summary>
	/// Gets or sets the sky color at the zenith.
	/// </summary>
	public Vector3 SkyZenithColor { get; set; } = new(0.12f, 0.34f, 0.72f);

	/// <summary>
	/// Gets or sets the camera near plane.
	/// </summary>
	public float NearPlane { get; set; } = 0.1f;

	/// <summary>
	/// Gets or sets the camera far plane.
	/// </summary>
	public float FarPlane { get; set; } = 200f;

	/// <summary>
	/// Gets or sets the water depth over which the shoreline fades from transparent to opaque.
	/// </summary>
	public float EdgeFactor { get; set; } = 1f;

	/// <inheritdoc/>
	/// <exception cref="NotSupportedException">
	/// <paramref name="variant"/> is not <see cref="EffectVariant.Default"/>.
	/// </exception>
	public override BaseEffect GetEffect(EffectVariant variant)
	{
		if (variant != EffectVariant.Default)
		{
			throw new NotSupportedException(
				$"Water materials do not support the '{variant}' effect variant.");
		}

		return EffectCache.GetWater();
	}

	/// <inheritdoc/>
	public override void Apply(BaseEffect effect)
	{
		ArgumentNullException.ThrowIfNull(effect);

		if (effect is not WaterEffect water)
		{
			return;
		}

		water.ApplySettings(Settings);
		water.Time = Time;
		water.SkyHorizonColor = SkyHorizonColor;
		water.SkyZenithColor = SkyZenithColor;
		water.NearPlane = NearPlane;
		water.FarPlane = FarPlane;
		water.EdgeFactor = EdgeFactor;
	}
}
