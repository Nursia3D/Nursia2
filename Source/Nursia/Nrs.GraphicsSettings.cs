namespace Nursia;

public static partial class Nrs
{
	/// <summary>
	/// Provides global rendering settings.
	/// </summary>
	public static class GraphicsSettings
	{
		/// <summary>
		/// Gets or sets whether FXAA post-processing is applied when presenting the frame.
		/// </summary>
		public static bool FxaaEnabled { get; set; } = true;
	}
}
