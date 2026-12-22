using Microsoft.Xna.Framework;

namespace Nursia.SceneGraph.Water;

/// <summary>
/// Identifies the water normal map texture used by a water surface.
/// </summary>
public enum WaterNormalMap
{
	/// <summary>
	/// Calm lake normal map.
	/// </summary>
	Lake,

	/// <summary>
	/// Stronger ocean normal map.
	/// </summary>
	Ocean
}

/// <summary>
/// Appearance settings for a <see cref="WaterNode"/>.
/// </summary>
public sealed class WaterSettings
{
	/// <summary>
	/// Gets or sets the normal map used for animated ripples.
	/// </summary>
	public WaterNormalMap NormalMap { get; set; } = WaterNormalMap.Ocean;

	/// <summary>
	/// Gets or sets the tint multiplied with the refracted scene color.
	/// </summary>
	public Vector3 WaterTint { get; set; } = new(0.85f, 0.93f, 0.97f);

	/// <summary>
	/// Gets or sets the color deep water fades toward.
	/// </summary>
	public Vector3 WaterColor { get; set; } = new(0.06f, 0.25f, 0.33f);

	/// <summary>
	/// Gets or sets the water depth at which murkiness starts.
	/// </summary>
	public float MurkinessStart { get; set; } = 1f;

	/// <summary>
	/// Gets or sets the rate at which deeper water fades toward <see cref="WaterColor"/>.
	/// </summary>
	public float MurkinessFactor { get; set; } = 8f;

	/// <summary>
	/// Gets or sets the strength of the normal-map ripples.
	/// </summary>
	public float WaveStrength { get; set; } = 1f;

	/// <summary>
	/// Gets or sets the specular highlight power.
	/// </summary>
	public float SpecularPower { get; set; } = 128f;

	/// <summary>
	/// Gets or sets the normal-map tiling factor.
	/// </summary>
	public float NormalTiling { get; set; } = 0.09f;
}
