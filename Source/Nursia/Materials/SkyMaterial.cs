using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;

namespace Nursia.Materials;

/// <summary>
/// Material that renders the procedural sky.
/// </summary>
public sealed class SkyMaterial : BaseMaterial
{
	/// <inheritdoc/>
	public override MaterialFlags Flags => MaterialFlags.None;

	/// <summary>
	/// Gets or sets the inverse view-projection matrix used to reconstruct view rays.
	/// </summary>
	public Matrix InverseViewProjection { get; set; } = Matrix.Identity;

	/// <summary>
	/// Gets or sets the world-space camera position.
	/// </summary>
	public Vector3 CameraPosition { get; set; }

	/// <summary>
	/// Gets or sets the normalized direction toward the sun.
	/// </summary>
	public Vector3 SunDirection { get; set; } = Vector3.Normalize(new Vector3(0.5f, 1f, 0.4f));

	/// <summary>
	/// Gets or sets the color of the sun.
	/// </summary>
	public Vector3 SunColor { get; set; } = Vector3.One;

	/// <summary>
	/// Gets or sets the sky color at the zenith.
	/// </summary>
	public Vector3 ZenithColor { get; set; } = new(0.12f, 0.34f, 0.72f);

	/// <summary>
	/// Gets or sets the sky color at the horizon.
	/// </summary>
	public Vector3 HorizonColor { get; set; } = new(0.62f, 0.78f, 0.92f);

	/// <summary>
	/// Gets or sets the sky color below the horizon.
	/// </summary>
	public Vector3 GroundColor { get; set; } = new(0.22f, 0.26f, 0.30f);

	/// <summary>
	/// Gets or sets the angular radius of the sun disc in radians.
	/// </summary>
	public float SunSize { get; set; } = 0.012f;

	/// <summary>
	/// Gets or sets the strength of the atmospheric haze and sun glow.
	/// </summary>
	public float AtmosphereStrength { get; set; } = 1f;

	/// <inheritdoc/>
	/// <exception cref="NotSupportedException">
	/// <paramref name="variant"/> is not <see cref="EffectVariant.Default"/>.
	/// </exception>
	public override BaseEffect GetEffect(EffectVariant variant)
	{
		if (variant != EffectVariant.Default)
		{
			throw new NotSupportedException(
				$"Sky materials do not support the '{variant}' effect variant.");
		}

		return EffectCache.GetSky();
	}

	/// <inheritdoc/>
	public override void Apply(BaseEffect effect)
	{
		ArgumentNullException.ThrowIfNull(effect);

		if (effect is not SkyEffect sky)
		{
			return;
		}

		sky.InverseViewProjection = InverseViewProjection;
		sky.CameraPosition = CameraPosition;
		sky.SunDirection = SunDirection;
		sky.SunColor = SunColor;
		sky.ZenithColor = ZenithColor;
		sky.HorizonColor = HorizonColor;
		sky.GroundColor = GroundColor;
		sky.SunSize = SunSize;
		sky.AtmosphereStrength = AtmosphereStrength;
	}
}
