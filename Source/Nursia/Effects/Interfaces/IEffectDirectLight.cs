using Microsoft.Xna.Framework;

namespace Nursia.Effects;

/// <summary>
/// Exposes directional light properties for effects that support direct lighting.
/// </summary>
public interface IEffectDirectLight
{
	/// <summary>
	/// Gets or sets the color of ambient lighting.
	/// </summary>
	Vector3 AmbientLightColor { get; set; }

	/// <summary>
	/// Gets or sets the direction the directional light travels.
	/// </summary>
	Vector3 LightDirection { get; set; }

	/// <summary>
	/// Gets or sets the diffuse color of the directional light.
	/// </summary>
	Vector3 LightColor { get; set; }
}
