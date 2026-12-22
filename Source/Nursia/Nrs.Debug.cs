namespace Nursia;

/// <summary>
/// Selects what the renderer visualizes for debugging.
/// </summary>
public enum DebugRenderType
{
	/// <summary>
	/// The normal rendered scene.
	/// </summary>
	Normal,

	/// <summary>
	/// The scene depth buffer.
	/// </summary>
	DepthBuffer,

	/// <summary>
	/// The opaque screen buffer before the screen-buffer pass.
	/// </summary>
	ScreenBuffer
}

public static partial class Nrs
{
	/// <summary>
	/// Provides global debug rendering options.
	/// </summary>
	public static class Debug
	{
		/// <summary>
		/// Gets or sets whether terrain patches are tinted according to their selected LOD.
		/// </summary>
		public static bool ShowTerrainLods { get; set; }

		/// <summary>
		/// Gets or sets whether meshes are rendered in wireframe mode.
		/// </summary>
		public static bool Wireframe { get; set; }

		/// <summary>
		/// Gets or sets whether bounding spheres are drawn for rendered mesh parts.
		/// </summary>
		public static bool ShowBoundingSpheres { get; set; }

		/// <summary>
		/// Gets or sets what the renderer visualizes.
		/// </summary>
		public static DebugRenderType RenderType { get; set; } = DebugRenderType.Normal;
	}
}
