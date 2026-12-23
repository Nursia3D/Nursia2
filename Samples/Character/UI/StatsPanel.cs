using Nursia;

namespace Character.UI;

public partial class StatsPanel
{
	public StatsPanel()
	{
		BuildUI();

		_fxaaCheck.IsChecked = Nrs.GraphicsSettings.FxaaEnabled;
		_fxaaCheck.IsCheckedChanged += (_, _) =>
			Nrs.GraphicsSettings.FxaaEnabled = _fxaaCheck.IsChecked;

		_wireframeCheck.IsChecked = Nrs.Debug.Wireframe;
		_wireframeCheck.IsCheckedChanged += (_, _) =>
			Nrs.Debug.Wireframe = _wireframeCheck.IsChecked;

		_showBoundingSpheresCheck.IsChecked = Nrs.Debug.ShowBoundingSpheres;
		_showBoundingSpheresCheck.IsCheckedChanged += (_, _) =>
			Nrs.Debug.ShowBoundingSpheres = _showBoundingSpheresCheck.IsChecked;

		_renderTypeCombo.SelectedIndex = Nrs.Debug.RenderType switch
		{
			DebugRenderType.DepthBuffer => 1,
			DebugRenderType.ScreenBuffer => 2,
			_ => 0
		};
		_renderTypeCombo.SelectedIndexChanged += (_, _) =>
			Nrs.Debug.RenderType = _renderTypeCombo.SelectedIndex switch
			{
				1 => DebugRenderType.DepthBuffer,
				2 => DebugRenderType.ScreenBuffer,
				_ => DebugRenderType.Normal
			};
	}

	/// <summary>
	/// Updates the counters shown by the panel.
	/// </summary>
	public void SetValues(
		double fps,
		double frameTimeMs,
		int drawCalls,
		int triangles,
		int effectSwitches)
	{
		_fpsLabel.Text = FormattableString.Invariant($"{fps:0.0} FPS  {frameTimeMs:0.0} ms");
		_drawCallsLabel.Text = FormattableString.Invariant($"Draw calls: {drawCalls}");
		_effectSwitchesLabel.Text = FormattableString.Invariant($"Effect switches: {effectSwitches}");
		_trianglesLabel.Text = FormattableString.Invariant($"Triangles: {triangles:N0}");
	}
}
