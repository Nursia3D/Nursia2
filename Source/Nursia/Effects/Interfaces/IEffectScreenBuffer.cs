using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Marks an effect that needs the opaque scene color copy and is rendered after the opaque scene.
/// </summary>
public interface IEffectScreenBuffer
{
	/// <summary>
	/// Gets or sets the screen-space copy of the opaque scene.
	/// </summary>
	Texture2D? ScreenBuffer { get; set; }
}
