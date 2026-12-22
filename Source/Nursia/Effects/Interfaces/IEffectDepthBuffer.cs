using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Marks an effect that needs the scene depth buffer.
/// </summary>
public interface IEffectDepthBuffer
{
	/// <summary>
	/// Gets or sets the projected-depth texture of the opaque scene.
	/// </summary>
	Texture2D? DepthBuffer { get; set; }
}
