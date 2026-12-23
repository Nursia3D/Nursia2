using Nursia.Graphics;
using Xunit;

namespace Nursia.Tests;

public sealed class RenderStatisticsTests
{
	[Fact]
	public void Reset_ClearsAllCounters()
	{
		var statistics = new RenderStatistics
		{
			DrawCalls = 12,
			Triangles = 345,
			Lines = 67,
			EffectSwitches = 8
		};

		statistics.Reset();

		Assert.Equal(0, statistics.DrawCalls);
		Assert.Equal(0, statistics.Triangles);
		Assert.Equal(0, statistics.Lines);
		Assert.Equal(0, statistics.EffectSwitches);
	}
}
