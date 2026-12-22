using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.SceneGraph.Landscape;

/// <summary>
/// Describes a texture layer of a terrain.
/// </summary>
public sealed class TerrainLayer
{
	/// <summary>
	/// Gets or sets the diffuse texture of the layer. When <see langword="null"/>, a white
	/// texture is used.
	/// </summary>
	public Texture2D? Texture { get; set; }

	/// <summary>
	/// Gets or sets the texture repeat count across the terrain.
	/// </summary>
	public Vector2 Repeat { get; set; } = Vector2.One;

	/// <summary>
	/// Gets or sets the blend map texture used to blend this layer with the previous layer.
	/// </summary>
	public Texture2D? BlendTexture { get; set; }

	/// <summary>
	/// Gets or sets the blend map channel: 0 = red, 1 = green, 2 = blue, 3 = alpha.
	/// </summary>
	public int BlendChannel { get; set; }
}
