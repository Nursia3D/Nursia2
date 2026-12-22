using Microsoft.Xna.Framework;
using Nursia;
using Nursia.Graphics;

namespace Terrain
{
	public partial class DebugOverlay
	{
		public DebugOverlay()
		{
			BuildUI();

			_terrainLodsCheck.IsCheckedChanged += (_, _) =>
				Nrs.Debug.ShowTerrainLods = _terrainLodsCheck.IsChecked;
			Nrs.Debug.ShowTerrainLods = _terrainLodsCheck.IsChecked;

			_wireframeCheck.IsCheckedChanged += (_, _) =>
				Nrs.Debug.Wireframe = _wireframeCheck.IsChecked;
			Nrs.Debug.Wireframe = _wireframeCheck.IsChecked;

			_showBoundingSpheresCheck.IsCheckedChanged += (_, _) =>
				Nrs.Debug.ShowBoundingSpheres = _showBoundingSpheresCheck.IsChecked;
			Nrs.Debug.ShowBoundingSpheres = _showBoundingSpheresCheck.IsChecked;
		}

		public bool ShowTerrainLods
		{
			get => _terrainLodsCheck.IsChecked;
			set
			{
				_terrainLodsCheck.IsChecked = value;
				Nrs.Debug.ShowTerrainLods = value;
			}
		}

		public bool Wireframe
		{
			get => _wireframeCheck.IsChecked;
			set
			{
				_wireframeCheck.IsChecked = value;
				Nrs.Debug.Wireframe = value;
			}
		}

		public bool ShowBoundingSpheres
		{
			get => _showBoundingSpheresCheck.IsChecked;
			set
			{
				_showBoundingSpheresCheck.IsChecked = value;
				Nrs.Debug.ShowBoundingSpheres = value;
			}
		}

		public void Update(
			Camera camera,
			RenderStatistics? statistics,
			float fps,
			double elapsedMilliseconds)
		{
			_fpsLabel.Text = $"FPS: {fps:F0}";
			_timeLabel.Text = $"Time: {elapsedMilliseconds:N0} ms";
			_positionLabel.Text =
				$"Position: {camera.Position.X:F1}, {camera.Position.Y:F1}, {camera.Position.Z:F1}";
			_yawLabel.Text = $"Yaw: {MathHelper.ToDegrees(camera.Yaw):F1}°";
			_pitchLabel.Text = $"Pitch: {MathHelper.ToDegrees(camera.Pitch):F1}°";
			_rollLabel.Text = $"Roll: {MathHelper.ToDegrees(camera.Roll):F1}°";

			if (statistics is null)
			{
				_drawCallsLabel.Text = "Draw calls: 0";
				_trianglesLabel.Text = "Triangles: 0";
			}
			else
			{
				_drawCallsLabel.Text = $"Draw calls: {statistics.DrawCalls}";
				_trianglesLabel.Text = $"Triangles: {statistics.Triangles:N0}";
			}
		}
	}
}
