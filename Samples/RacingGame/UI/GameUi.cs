using Microsoft.Xna.Framework;
using Myra;
using Myra.Graphics2D.UI;
using Myra.Graphics2D.UI.Styles;
using Nursia;

namespace RacingGame;

public partial class GameUi
{
	private readonly Desktop _desktop;

	public GameUi()
	{
		BuildUI();
		_countdownLabel.Font = DefaultAssets.DebugFontSystem.GetFont(96f);
		_countdownPanel.Visible = false;

		_terrainLodsCheck.IsChecked = Nrs.Debug.ShowTerrainLods;
		_terrainLodsCheck.IsCheckedChanged += (_, _) =>
			Nrs.Debug.ShowTerrainLods = _terrainLodsCheck.IsChecked;

		_wireframeCheck.IsChecked = Nrs.Debug.Wireframe;
		_wireframeCheck.IsCheckedChanged += (_, _) =>
			Nrs.Debug.Wireframe = _wireframeCheck.IsChecked;

		_showBoundingSpheresCheck.IsChecked = Nrs.Debug.ShowBoundingSpheres;
		_showBoundingSpheresCheck.IsCheckedChanged += (_, _) =>
			Nrs.Debug.ShowBoundingSpheres = _showBoundingSpheresCheck.IsChecked;

		_fxaaCheck.IsChecked = Nrs.GraphicsSettings.FxaaEnabled;
		_fxaaCheck.IsCheckedChanged += (_, _) =>
			Nrs.GraphicsSettings.FxaaEnabled = _fxaaCheck.IsChecked;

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

		_desktop = new Desktop { Root = this };
	}

	public void Update(
		double fps,
		double frameTimeMs,
		int drawCalls,
		int triangles,
		int effectSwitches,
		Vector3 position,
		float speedMetersPerSecond,
		int lap,
		float lapTime,
		float bestLap,
		int racePosition,
		int totalCars,
		string? countdownText)
	{
		_speedLabel.Text = FormattableString.Invariant($"{MathF.Abs(speedMetersPerSecond) * 3.6f:0} km/h");
		_racePositionLabel.Text = FormattableString.Invariant($"POS {racePosition} / {totalCars}");
		_countdownLabel.Text = countdownText ?? string.Empty;
		_countdownPanel.Visible = countdownText is not null;
		_lapLabel.Text = FormattableString.Invariant($"LAP {lap}");
		_timeLabel.Text = $"TIME {FormatTime(lapTime)}";
		_bestLabel.Text = float.IsPositiveInfinity(bestLap)
			? "BEST --:--.--"
			: $"BEST {FormatTime(bestLap)}";

		_fpsLabel.Text = FormattableString.Invariant($"FPS: {fps:0.0}  ({frameTimeMs:0.0} ms)");
		_drawCallsLabel.Text = FormattableString.Invariant($"Draw calls: {drawCalls}");
		_effectSwitchesLabel.Text = FormattableString.Invariant($"Effect switches: {effectSwitches}");
		_trianglesLabel.Text = FormattableString.Invariant($"Triangles: {triangles:N0}");
		_positionLabel.Text = FormattableString.Invariant(
			$"Position: {position.X:0.0}, {position.Y:0.0}, {position.Z:0.0}");
	}

	public void Render()
	{
		_desktop.Render();
	}

	public void Dispose()
	{
		_desktop.Dispose();
	}

	private static string FormatTime(float seconds)
	{
		int minutes = (int)(seconds / 60f);
		float remaining = seconds - minutes * 60f;
		return FormattableString.Invariant($"{minutes}:{remaining:00.00}");
	}
}
