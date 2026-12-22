namespace Nursia;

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
	}
}
