namespace RacingGame;

internal static class Noise
{
	public static float SmoothStep(float edge0, float edge1, float value)
	{
		float t = Math.Clamp((value - edge0) / (edge1 - edge0), 0f, 1f);
		return t * t * (3f - 2f * t);
	}

	public static float Lerp(float from, float to, float amount)
	{
		return from + (to - from) * amount;
	}

	public static float Fbm(float x, float y, int octaves, int seed)
	{
		float sum = 0f;
		float amplitude = 0.5f;
		float total = 0f;

		for (int i = 0; i < octaves; ++i)
		{
			sum += ValueNoise(x, y, seed + i * 31) * amplitude;
			total += amplitude;
			x *= 2.03f;
			y *= 2.03f;
			amplitude *= 0.5f;
		}

		return sum / total;
	}

	public static float ValueNoise(float x, float y, int seed)
	{
		int x0 = (int)MathF.Floor(x);
		int y0 = (int)MathF.Floor(y);
		float tx = x - x0;
		float ty = y - y0;
		tx = tx * tx * (3f - 2f * tx);
		ty = ty * ty * (3f - 2f * ty);

		float n00 = Hash(x0, y0, seed);
		float n10 = Hash(x0 + 1, y0, seed);
		float n01 = Hash(x0, y0 + 1, seed);
		float n11 = Hash(x0 + 1, y0 + 1, seed);
		float nx0 = n00 + (n10 - n00) * tx;
		float nx1 = n01 + (n11 - n01) * tx;
		return nx0 + (nx1 - nx0) * ty;
	}

	public static float TileFbm(float u, float v, int octaves, int seed)
	{
		float sum = 0f;
		float amplitude = 0.5f;
		float total = 0f;
		int period = 4;

		for (int i = 0; i < octaves; ++i)
		{
			sum += TileNoise(u * period, v * period, period, seed + i * 31) * amplitude;
			total += amplitude;
			amplitude *= 0.5f;
			period *= 2;
		}

		return sum / total;
	}

	public static float TileNoise(float x, float y, int period, int seed)
	{
		int x0 = (int)MathF.Floor(x);
		int y0 = (int)MathF.Floor(y);
		int x1 = x0 + 1;
		int y1 = y0 + 1;
		float tx = x - x0;
		float ty = y - y0;
		tx = tx * tx * (3f - 2f * tx);
		ty = ty * ty * (3f - 2f * ty);

		int px0 = Wrap(x0, period);
		int px1 = Wrap(x1, period);
		int py0 = Wrap(y0, period);
		int py1 = Wrap(y1, period);

		float n00 = Hash(px0, py0, seed);
		float n10 = Hash(px1, py0, seed);
		float n01 = Hash(px0, py1, seed);
		float n11 = Hash(px1, py1, seed);
		float nx0 = n00 + (n10 - n00) * tx;
		float nx1 = n01 + (n11 - n01) * tx;
		return nx0 + (nx1 - nx0) * ty;
	}

	public static float Hash(int x, int y, int seed)
	{
		uint hash = unchecked((uint)(x * 374761393 + y * 668265263 + seed * 1442695041));
		hash = unchecked((hash ^ (hash >> 13)) * 1274126177u);
		hash ^= hash >> 16;
		return (hash & 0xffffu) / 65535f;
	}

	private static int Wrap(int value, int period)
	{
		int result = value % period;
		return result < 0 ? result + period : result;
	}
}
