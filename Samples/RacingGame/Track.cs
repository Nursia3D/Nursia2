using Microsoft.Xna.Framework;
using Nursia.SceneGraph.Landscape;

namespace RacingGame;

internal readonly record struct TrackLocation(
	Vector3 Point,
	Vector3 Tangent,
	float Distance,
	float DistanceAlong);

internal sealed class Track
{
	public const int SampleCount = 512;
	public const int TerrainResolution = 257;
	public const float TerrainWorldSize = 1024f;
	public const float TerrainHalfSize = TerrainWorldSize * 0.5f;
	public const float CellSize = TerrainWorldSize / (TerrainResolution - 1);
	public const float TerrainHeightScale = 60f;
	public const float WaterLevel = 8f;
	public const float RoadHalfWidth = 8f;
	public const float RoadShoulderWidth = 30f;
	public const float StartGridBackDistance = 24f;

	private const float TwoPi = MathF.PI * 2f;
	private const int SearchRadius = 96;
	private const float LakeCrossingAngle = MathF.PI;
	private const float LakeCrossingDip = 200f;
	private const float LakeCrossingWidth = 1.2f;
	private const float StartAngle = MathF.PI - 1.05f;

	private readonly Vector3[] _points;
	private readonly Vector3[] _tangents;
	private readonly float[] _distances;
	private readonly float[] _segmentLengths;

	public Track()
	{
		_points = new Vector3[SampleCount];
		_tangents = new Vector3[SampleCount];
		_distances = new float[SampleCount];
		_segmentLengths = new float[SampleCount];

		for (int i = 0; i < SampleCount; ++i)
		{
			float theta = TwoPi * i / SampleCount;
			float angularOffset = MathF.IEEERemainder(theta - LakeCrossingAngle, TwoPi);
			float radius = 330f
				+ 55f * MathF.Sin(2f * theta + 0.5f)
				+ 28f * MathF.Cos(3f * theta)
				- LakeCrossingDip * MathF.Exp(-(angularOffset / LakeCrossingWidth) * (angularOffset / LakeCrossingWidth));
			float elevation = 18f
				+ 3.6f * MathF.Sin(2f * theta + 0.9f)
				+ 1.8f * MathF.Sin(5f * theta + 0.2f)
				+ 0.8f * MathF.Sin(7f * theta + 1.3f);

			_points[i] = new Vector3(
				MathF.Cos(theta) * radius,
				elevation,
				MathF.Sin(theta) * radius);
		}

		float distance = 0f;
		for (int i = 0; i < SampleCount; ++i)
		{
			int next = (i + 1) % SampleCount;
			Vector3 tangent = _points[next] - _points[i];
			float length = tangent.Length();
			_segmentLengths[i] = length;
			_distances[i] = distance;
			distance += length;
		}

		TotalLength = distance;

		int startIndex = (int)MathF.Round(StartAngle / TwoPi * SampleCount) % SampleCount;
		StartDistance = _distances[startIndex];

		for (int i = 0; i < SampleCount; ++i)
		{
			int previous = (i + SampleCount - 1) % SampleCount;
			int next = (i + 1) % SampleCount;
			_tangents[i] = Vector3.Normalize(_points[next] - _points[previous]);
		}
	}

	public float TotalLength { get; }

	public float StartDistance { get; }

	public TrackLocation GetStartLocation()
	{
		return GetLocationAtDistance(StartDistance);
	}

	public TrackLocation GetStartGridLocation()
	{
		return GetLocationAtDistance(StartDistance - StartGridBackDistance);
	}

	public float NormalizeProgress(float distanceAlong)
	{
		float relative = (distanceAlong - StartDistance) % TotalLength;
		return relative < 0f ? relative + TotalLength : relative;
	}

	public TrackLocation GetLocationAtDistance(float distanceAlong)
	{
		distanceAlong %= TotalLength;
		if (distanceAlong < 0f)
		{
			distanceAlong += TotalLength;
		}

		int low = 0;
		int high = SampleCount - 1;
		while (low < high)
		{
			int middle = (low + high + 1) >> 1;
			if (_distances[middle] <= distanceAlong)
			{
				low = middle;
			}
			else
			{
				high = middle - 1;
			}
		}

		int index = low;
		int next = (index + 1) % SampleCount;
		float segmentLength = _segmentLengths[index];
		float t = segmentLength > 0f
			? Math.Clamp((distanceAlong - _distances[index]) / segmentLength, 0f, 1f)
			: 0f;
		Vector3 point = Vector3.Lerp(_points[index], _points[next], t);
		Vector3 tangent = Vector3.Normalize(_points[next] - _points[index]);

		return new TrackLocation(point, tangent, 0f, distanceAlong);
	}

	public TrackLocation Nearest(float x, float z)
	{
		float phi = MathF.Atan2(z, x);
		if (phi < 0f)
		{
			phi += TwoPi;
		}

		int center = (int)MathF.Round(phi / TwoPi * SampleCount) & (SampleCount - 1);
		int nearestIndex = center;
		float nearestDistanceSquared = float.PositiveInfinity;

		for (int offset = -SearchRadius; offset <= SearchRadius; ++offset)
		{
			int index = (center + offset) & (SampleCount - 1);
			Vector3 point = _points[index];
			float dx = x - point.X;
			float dz = z - point.Z;
			float distanceSquared = dx * dx + dz * dz;
			if (distanceSquared < nearestDistanceSquared)
			{
				nearestDistanceSquared = distanceSquared;
				nearestIndex = index;
			}
		}

		int previous = (nearestIndex + SampleCount - 1) % SampleCount;
		int next = (nearestIndex + 1) % SampleCount;
		TrackLocation before = ProjectOnSegment(x, z, previous, nearestIndex);
		TrackLocation after = ProjectOnSegment(x, z, nearestIndex, next);
		return before.Distance < after.Distance ? before : after;
	}

	public static float YawFromTangent(Vector3 tangent)
	{
		float lengthSquared = tangent.X * tangent.X + tangent.Z * tangent.Z;
		if (lengthSquared < 1e-8f)
		{
			return 0f;
		}

		float inverseLength = 1f / MathF.Sqrt(lengthSquared);
		float fx = tangent.X * inverseLength;
		float fz = tangent.Z * inverseLength;
		return MathF.Atan2(-fx, -fz);
	}

	public HeightField CreateHeightField()
	{
		var heightField = new HeightField(TerrainResolution, TerrainResolution);
		float half = (TerrainResolution - 1) * 0.5f;

		for (int row = 0; row < TerrainResolution; ++row)
		{
			float z = (row - half) * CellSize;
			for (int column = 0; column < TerrainResolution; ++column)
			{
				float x = (column - half) * CellSize;
				heightField[column, row] = ComputeWorldHeight(x, z) / TerrainHeightScale;
			}
		}

		return heightField;
	}

	public Color[] BuildSplatMap(HeightField heightField, int resolution, int seed = 41)
	{
		ArgumentNullException.ThrowIfNull(heightField);

		if (resolution < 2)
		{
			throw new ArgumentOutOfRangeException(nameof(resolution), resolution, "Splat resolution must be at least 2.");
		}

		var colors = new Color[resolution * resolution];
		float last = resolution - 1;
		float worldStep = TerrainWorldSize / last;

		for (int row = 0; row < resolution; ++row)
		{
			float z = TerrainHalfSize - row * worldStep;
			for (int column = 0; column < resolution; ++column)
			{
				float x = -TerrainHalfSize + column * worldStep;
				float worldHeight = SampleWorldHeight(heightField, x, z);
				float heightLeft = SampleWorldHeight(heightField, x - 4f, z);
				float heightRight = SampleWorldHeight(heightField, x + 4f, z);
				float heightDown = SampleWorldHeight(heightField, x, z - 4f);
				float heightUp = SampleWorldHeight(heightField, x, z + 4f);
				float slope = MathF.Sqrt(
					(heightRight - heightLeft) * (heightRight - heightLeft)
					+ (heightUp - heightDown) * (heightUp - heightDown)) / 8f;

				TrackLocation location = Nearest(x, z);
				float road = 1f - Noise.SmoothStep(RoadHalfWidth - 1f, RoadHalfWidth + 1.25f, location.Distance);
				float sand = (1f - road) * (1f - Noise.SmoothStep(WaterLevel + 1.5f, WaterLevel + 5.5f, worldHeight));
				float steepness = Noise.SmoothStep(0.38f, 0.85f, slope);
				float highGround = Noise.SmoothStep(34f, 46f, worldHeight);
				float rock = (1f - road) * (1f - sand) * Math.Clamp(steepness + 0.4f * highGround, 0f, 1f);
				float grass = MathF.Max(0f, 1f - road - sand - rock);

				float variation = (Noise.Fbm(x * 0.025f, z * 0.025f, 2, seed) - 0.5f) * 0.25f;
				grass *= 1f + variation;
				rock *= 1f - variation;
				grass = MathF.Max(0f, grass);
				rock = MathF.Max(0f, rock);

				float sum = grass + rock + sand + road;
				if (sum <= 0f)
				{
					grass = 1f;
					sum = 1f;
				}

				colors[row * resolution + column] = new Color(
					ToByte(grass / sum),
					ToByte(rock / sum),
					ToByte(sand / sum),
					ToByte(road / sum));
			}
		}

		return colors;
	}

	private float ComputeWorldHeight(float x, float z)
	{
		float n1 = Noise.Fbm(x * 0.0048f + 2.7f, z * 0.0048f - 1.4f, 4, 17);
		float n2 = Noise.Fbm(x * 0.016f - 5.1f, z * 0.016f + 3.3f, 3, 29);
		float baseHeight = 15.5f + 9f * n1 + 3f * n2;

		float radius = MathF.Sqrt(x * x + z * z);
		float outer = Noise.SmoothStep(385f, 505f, radius);
		baseHeight += outer * (9f + 14f * n1);

		float lake = Noise.SmoothStep(238f, 150f, radius);
		float lakeBed = 1f + n2 * 1.5f;
		baseHeight = Noise.Lerp(baseHeight, lakeBed, lake);

		TrackLocation location = Nearest(x, z);
		float flat = 1f - Noise.SmoothStep(RoadHalfWidth + 0.5f, RoadShoulderWidth, location.Distance);
		return Noise.Lerp(baseHeight, location.Point.Y, flat);
	}

	private TrackLocation ProjectOnSegment(float x, float z, int startIndex, int endIndex)
	{
		Vector3 start = _points[startIndex];
		Vector3 end = _points[endIndex];
		float abx = end.X - start.X;
		float abz = end.Z - start.Z;
		float lengthSquared = abx * abx + abz * abz;
		float t = lengthSquared > 1e-8f
			? Math.Clamp(((x - start.X) * abx + (z - start.Z) * abz) / lengthSquared, 0f, 1f)
			: 0f;

		float px = start.X + abx * t;
		float pz = start.Z + abz * t;
		float dx = x - px;
		float dz = z - pz;
		float distance = MathF.Sqrt(dx * dx + dz * dz);
		float y = Noise.Lerp(start.Y, end.Y, t);
		Vector3 tangent = Vector3.Normalize(end - start);
		float distanceAlong = _distances[startIndex] + _segmentLengths[startIndex] * t;

		return new TrackLocation(new Vector3(px, y, pz), tangent, distance, distanceAlong);
	}

	private static float SampleWorldHeight(HeightField heightField, float x, float z)
	{
		float half = (heightField.Columns - 1) * 0.5f;
		float column = x / CellSize + half;
		float row = z / CellSize + half;
		return heightField.GetHeight(column, row) * TerrainHeightScale;
	}

	private static byte ToByte(float value)
	{
		return (byte)Math.Clamp((int)MathF.Round(value * 255f), 0, 255);
	}
}
