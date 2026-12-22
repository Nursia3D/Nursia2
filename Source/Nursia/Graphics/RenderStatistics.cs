namespace Nursia.Graphics;

/// <summary>
/// Accumulates primitive counters for the current or last rendered frame.
/// </summary>
public sealed class RenderStatistics
{
	/// <summary>
	/// Gets the number of draw calls issued.
	/// </summary>
	public int DrawCalls { get; internal set; }

	/// <summary>
	/// Gets the number of rendered triangles.
	/// </summary>
	public int Triangles { get; internal set; }

	/// <summary>
	/// Gets the number of rendered lines.
	/// </summary>
	public int Lines { get; internal set; }

	internal void Reset()
	{
		DrawCalls = 0;
		Triangles = 0;
		Lines = 0;
	}
}
