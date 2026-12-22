using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.SceneGraph.Landscape;

/// <summary>
/// Describes a paint texture layer of a terrain.
/// </summary>
public sealed class TerrainLayer
{
	/// <summary>
	/// Gets or sets the paint texture of the layer. When <see langword="null"/>, a white
	/// texture is used.
	/// </summary>
	public Texture2D? Texture { get; set; }

	/// <summary>
	/// Gets or sets the texture repeat count across the terrain.
	/// </summary>
	public Vector2 Repeat { get; set; } = Vector2.One;

	/// <summary>
	/// Gets or sets the blend mask dotted with the splat texture RGBA channels to produce this
	/// layer's weight. For example, red channel weight uses (1, 0, 0, 0).
	/// </summary>
	public Vector4 BlendMask { get; set; } = new(1f, 0f, 0f, 0f);

	/// <summary>
	/// Gets or sets the color tint multiplied with the paint texture.
	/// </summary>
	public Vector4 Tint { get; set; } = Vector4.One;
}
