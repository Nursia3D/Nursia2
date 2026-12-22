using Microsoft.Xna.Framework;
using Nursia.SceneGraph.Landscape;

namespace Terrain;

internal static class TerrainSplatMapBuilder
{
	private const float MacroNoiseFrequency = 9f;
	private const float DetailNoiseFrequency = 55f;
	private const float MacroNoiseWeight = 0.3f;
	private const float DetailNoiseWeight = 0.7f;

	private static readonly Vector4 GrassAxis = new(1f, 0f, 0f, 0f);

	public static Color[] BuildSplatMap(HeightField heightField, Vector3 scale, int resolution, int seed)
	{
		ArgumentNullException.ThrowIfNull(heightField);

		if (resolution < 2)
		{
			throw new ArgumentOutOfRangeException(nameof(resolution), resolution, "Splat resolution must be at least 2.");
		}

		WeightMapping mapping = BuildTileWeights(heightField, scale, 0, 0, heightField.Columns - 1, heightField.Rows - 1);
		var context = new SplatContext(seed);
		var colors = new Color[resolution * resolution];
		int spanX = heightField.Columns - 1;
		int spanZ = heightField.Rows - 1;
		int last = resolution - 1;

		for (int row = 0; row < resolution; ++row)
		{
			float sampleZ = spanZ * (1f - row / (float)last);
			for (int column = 0; column < resolution; ++column)
			{
				float sampleX = spanX * (column / (float)last);
				Vector4 weights = context.ComputeWeights(heightField, sampleX, sampleZ, mapping);
				colors[row * resolution + column] = Pack(weights);
			}
		}

		return colors;
	}

	private static WeightMapping BuildTileWeights(
		HeightField heightField,
		Vector3 scale,
		int sampleX1,
		int sampleZ1,
		int sampleX2,
		int sampleZ2)
	{
		int rawMinX = Math.Max(0, sampleX1 - 1);
		int rawMinZ = Math.Max(0, sampleZ1 - 1);
		int rawMaxX = Math.Min(heightField.Columns - 1, sampleX2 + 1);
		int rawMaxZ = Math.Min(heightField.Rows - 1, sampleZ2 + 1);
		int rawWidth = rawMaxX - rawMinX + 1;
		int rawHeight = rawMaxZ - rawMinZ + 1;

		var raw = new Vector4[rawWidth * rawHeight];
		for (int z = rawMinZ; z <= rawMaxZ; ++z)
		{
			for (int x = rawMinX; x <= rawMaxX; ++x)
			{
				raw[(z - rawMinZ) * rawWidth + (x - rawMinX)] = ComputeRawTileWeights(heightField, scale, x, z);
			}
		}

		int spanX = sampleX2 - sampleX1;
		int spanZ = sampleZ2 - sampleZ1;
		int width = spanX + 1;
		int height = spanZ + 1;
		var smoothed = new Vector4[width * height];

		for (int localZ = 0; localZ <= spanZ; ++localZ)
		{
			int globalZ = sampleZ1 + localZ;
			for (int localX = 0; localX <= spanX; ++localX)
			{
				int globalX = sampleX1 + localX;
				Vector4 sum = Vector4.Zero;
				float weightSum = 0f;

				for (int dz = -1; dz <= 1; ++dz)
				{
					int sampleZ = Math.Clamp(globalZ + dz, rawMinZ, rawMaxZ);
					for (int dx = -1; dx <= 1; ++dx)
					{
						int sampleX = Math.Clamp(globalX + dx, rawMinX, rawMaxX);
						float weight = (dx == 0 ? 2f : 1f) * (dz == 0 ? 2f : 1f);
						int rawIndex = (sampleZ - rawMinZ) * rawWidth + (sampleX - rawMinX);
						sum += raw[rawIndex] * weight;
						weightSum += weight;
					}
				}

				smoothed[localZ * width + localX] = sum / weightSum;
			}
		}

		return new WeightMapping(sampleX1, sampleZ1, spanX, spanZ, width, smoothed);
	}

	private static Vector4 ComputeRawTileWeights(HeightField heightField, Vector3 scale, int x, int z)
	{
		float height = Math.Clamp(heightField[x, z], 0f, 1f);
		float slope = ComputeSlope(heightField, scale, x, z);

		float snow = SmoothStep(0.66f, 0.82f, height)
			* (1f - 0.8f * SmoothStep(0.35f, 0.95f, slope));
		float rock = (SmoothStep(0.22f, 0.65f, slope)
			+ 0.35f * SmoothStep(0.5f, 0.78f, height))
			* (1f - 0.85f * snow);
		float sand = SmoothStep(0.22f, 0.46f, height)
			* (1f - SmoothStep(0.45f, 0.8f, slope))
			* (1f - snow);
		float grass = (1f - SmoothStep(0.4f, 0.68f, height))
			* (1f - 0.75f * SmoothStep(0.22f, 0.6f, slope))
			* (1f - snow)
			+ 0.03f;

		return Normalize(new Vector4(grass, rock, snow, sand));
	}

	private static float ComputeSlope(HeightField heightField, Vector3 scale, int x, int z)
	{
		int leftX = Math.Max(0, x - 1);
		int rightX = Math.Min(heightField.Columns - 1, x + 1);
		int upZ = Math.Max(0, z - 1);
		int downZ = Math.Min(heightField.Rows - 1, z + 1);

		float dx = (heightField[rightX, z] - heightField[leftX, z]) * scale.Y /
			MathF.Max((rightX - leftX) * scale.X, scale.X);
		float dz = (heightField[x, downZ] - heightField[x, upZ]) * scale.Y /
			MathF.Max((downZ - upZ) * scale.Z, scale.Z);
		return MathF.Sqrt(dx * dx + dz * dz);
	}

	private static Vector4 Normalize(Vector4 weights)
	{
		weights.X = MathF.Max(0f, weights.X);
		weights.Y = MathF.Max(0f, weights.Y);
		weights.Z = MathF.Max(0f, weights.Z);
		weights.W = MathF.Max(0f, weights.W);
		float sum = weights.X + weights.Y + weights.Z + weights.W;
		return sum > 0f ? weights / sum : GrassAxis;
	}

	private static Color Pack(Vector4 weights) => new(
		ToByte(weights.X),
		ToByte(weights.Y),
		ToByte(weights.Z),
		ToByte(weights.W));

	private static byte ToByte(float value) =>
		(byte)Math.Clamp((int)MathF.Round(value * 255f), 0, 255);

	private static float SmoothStep(float edge0, float edge1, float value)
	{
		float t = Math.Clamp((value - edge0) / (edge1 - edge0), 0f, 1f);
		return t * t * (3f - 2f * t);
	}

	private static float Fbm(float x, float y, int octaves, int seed)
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

	private static float ValueNoise(float x, float y, int seed)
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

	private static float Hash(int x, int y, int seed)
	{
		uint hash = unchecked((uint)(x * 374761393 + y * 668265263 + seed * 1442695041));
		hash = unchecked((hash ^ (hash >> 13)) * 1274126177u);
		hash ^= hash >> 16;
		return (hash & 0xffffu) / 65535f;
	}

	private sealed class WeightMapping
	{
		private readonly int _sampleX1;
		private readonly int _sampleZ1;
		private readonly int _spanX;
		private readonly int _spanZ;
		private readonly int _width;
		private readonly Vector4[] _weights;

		public WeightMapping(
			int sampleX1,
			int sampleZ1,
			int spanX,
			int spanZ,
			int width,
			Vector4[] weights)
		{
			_sampleX1 = sampleX1;
			_sampleZ1 = sampleZ1;
			_spanX = spanX;
			_spanZ = spanZ;
			_width = width;
			_weights = weights;
		}

		public void Sample(float sampleX, float sampleZ, out Vector4 weights)
		{
			float column = Math.Clamp(sampleX - _sampleX1, 0f, _spanX);
			float row = Math.Clamp(sampleZ - _sampleZ1, 0f, _spanZ);
			int x1 = Math.Min((int)column, _spanX - 1);
			int z1 = Math.Min((int)row, _spanZ - 1);
			int x2 = x1 + 1;
			int z2 = z1 + 1;
			float fx = column - x1;
			float fz = row - z1;

			int i00 = z1 * _width + x1;
			int i10 = z1 * _width + x2;
			int i01 = z2 * _width + x1;
			int i11 = z2 * _width + x2;

			Vector4 top = Vector4.Lerp(_weights[i00], _weights[i10], fx);
			Vector4 bottom = Vector4.Lerp(_weights[i01], _weights[i11], fx);
			weights = Vector4.Lerp(top, bottom, fz);
		}
	}

	private sealed class SplatContext
	{
		private readonly int _seed;

		public SplatContext(int seed)
		{
			_seed = seed;
		}

		public Vector4 ComputeWeights(
			HeightField heightField,
			float sampleX,
			float sampleZ,
			WeightMapping mapping)
		{
			mapping.Sample(sampleX, sampleZ, out Vector4 baseWeights);
			float u = heightField.Columns > 1 ? sampleX / (heightField.Columns - 1) : 0f;
			float v = heightField.Rows > 1 ? sampleZ / (heightField.Rows - 1) : 0f;
			float macro = Fbm(u * MacroNoiseFrequency, v * MacroNoiseFrequency, 2, unchecked(_seed + 911));
			float detail = Fbm(u * DetailNoiseFrequency, v * DetailNoiseFrequency, 2, unchecked(_seed + 1013));
			float variation = macro * MacroNoiseWeight + detail * DetailNoiseWeight - 0.5f;
			float accent = SmoothStep(0.35f, 0.85f, detail);

			float grass = baseWeights.X * (1f + variation * 0.5f);
			float rock = baseWeights.Y * (1f - variation * 0.5f);
			float snow = baseWeights.Z * (1f + variation * 0.25f);
			float sand = baseWeights.W * (1f - variation * 0.25f);

			rock += accent * 0.3f * (baseWeights.X + baseWeights.W);
			grass += accent * 0.12f * baseWeights.Y;
			rock += accent * 0.15f * baseWeights.Z;

			return Normalize(new Vector4(grass, rock, snow, sand));
		}
	}
}
