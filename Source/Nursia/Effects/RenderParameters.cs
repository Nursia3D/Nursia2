using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Holds the renderer-provided parameters for a single draw call.
/// </summary>
public sealed class RenderParameters
{
	/// <summary>
	/// Gets or sets the world transform applied to geometry.
	/// </summary>
	public Matrix World { get; set; } = Matrix.Identity;

	/// <summary>
	/// Gets or sets the camera view matrix.
	/// </summary>
	public Matrix View { get; set; } = Matrix.Identity;

	/// <summary>
	/// Gets or sets the camera projection matrix.
	/// </summary>
	public Matrix Projection { get; set; } = Matrix.Identity;

	/// <summary>
	/// Gets or sets the world-space position of the camera.
	/// </summary>
	public Vector3 CameraPosition { get; set; }

	/// <summary>
	/// Gets or sets the direction the direct light travels.
	/// </summary>
	public Vector3 LightDirection { get; set; } = Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f));

	/// <summary>
	/// Gets or sets the diffuse color of the direct light.
	/// </summary>
	public Vector3 LightColor { get; set; } = Vector3.One;

	/// <summary>
	/// Gets or sets the color of ambient lighting.
	/// </summary>
	public Vector3 AmbientLightColor { get; set; } = new(0.35f);

	/// <summary>
	/// Gets or sets whether fog is enabled.
	/// </summary>
	public bool FogEnabled { get; set; }

	/// <summary>
	/// Gets or sets the distance from the camera at which fogging begins.
	/// </summary>
	public float FogStart { get; set; }

	/// <summary>
	/// Gets or sets the distance from the camera at which fogging is fully applied.
	/// </summary>
	public float FogEnd { get; set; } = 1f;

	/// <summary>
	/// Gets or sets the color of the fog.
	/// </summary>
	public Vector3 FogColor { get; set; }

	/// <summary>
	/// Gets or sets the bone transforms for the skinned mesh being drawn, or
	/// <see langword="null"/> for a static mesh.
	/// </summary>
	public Matrix[]? SkinTransforms { get; set; }

	/// <summary>
	/// Gets or sets the screen-space copy of the opaque scene for screen-buffer effects.
	/// </summary>
	public Texture2D? ScreenBuffer { get; set; }

	/// <summary>
	/// Gets or sets the projected-depth texture of the opaque scene for depth-buffer effects.
	/// </summary>
	public Texture2D? DepthBuffer { get; set; }
}
