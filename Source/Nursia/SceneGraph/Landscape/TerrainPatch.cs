using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Graphics;

namespace Nursia.SceneGraph.Landscape;

/// <summary>
/// Represents a partitioned section of a terrain with its generated geometry levels.
/// </summary>
public sealed class TerrainPatch : IDisposable
{
	private readonly TerrainNode _terrain;
	private readonly HeightField _heightField;
	private readonly int _x1;
	private readonly int _z1;
	private readonly int _x2;
	private readonly int _z2;
	private readonly float _xOffset;
	private readonly float _zOffset;
	private readonly float _skirtScale;
	private readonly DrModelMeshPart?[] _levels;
	private bool _disposed;

	internal TerrainPatch(
		TerrainNode terrain,
		int row,
		int column,
		HeightField heightField,
		int x1,
		int z1,
		int x2,
		int z2,
		float xOffset,
		float zOffset,
		int maxStep,
		float skirtScale)
	{
		_terrain = terrain;
		_heightField = heightField;
		_x1 = x1;
		_z1 = z1;
		_x2 = x2;
		_z2 = z2;
		_xOffset = xOffset;
		_zOffset = zOffset;
		_skirtScale = skirtScale;

		Row = row;
		Column = column;

		int levelCount = 0;
		for (int step = 1; step <= maxStep; step *= 2)
		{
			++levelCount;
		}

		_levels = new DrModelMeshPart?[levelCount];
		Bounds = ComputeBounds();
	}

	/// <summary>
	/// Gets the row of the patch within the terrain patch grid.
	/// </summary>
	public int Row { get; }

	/// <summary>
	/// Gets the column of the patch within the terrain patch grid.
	/// </summary>
	public int Column { get; }

	/// <summary>
	/// Gets the number of generated detail levels for this patch.
	/// </summary>
	public int LevelCount => _levels.Length;

	/// <summary>
	/// Gets the local bounding box of the patch at its base detail level.
	/// </summary>
	public BoundingBox Bounds { get; }

	internal DrModelMeshPart GetMeshPart(int levelIndex)
	{
		ObjectDisposedException.ThrowIf(_disposed, this);

		if (levelIndex < 0 || levelIndex >= _levels.Length)
		{
			throw new ArgumentOutOfRangeException(nameof(levelIndex));
		}

		DrModelMeshPart? meshPart = _levels[levelIndex];
		if (meshPart is null)
		{
			meshPart = CreateMeshPart(1 << levelIndex);
			_levels[levelIndex] = meshPart;
		}

		return meshPart;
	}

	internal int SelectLevel(Camera? camera, Matrix world)
	{
		if (camera is null || _levels.Length <= 1)
		{
			return 0;
		}

		if (_disposed)
		{
			throw new ObjectDisposedException(nameof(TerrainPatch));
		}

		BoundingBox localBounds = Bounds;
		Vector3[] corners =
		[
			new Vector3(localBounds.Min.X, localBounds.Min.Y, localBounds.Min.Z),
			new Vector3(localBounds.Max.X, localBounds.Min.Y, localBounds.Min.Z),
			new Vector3(localBounds.Min.X, localBounds.Max.Y, localBounds.Min.Z),
			new Vector3(localBounds.Max.X, localBounds.Max.Y, localBounds.Min.Z),
			new Vector3(localBounds.Min.X, localBounds.Min.Y, localBounds.Max.Z),
			new Vector3(localBounds.Max.X, localBounds.Min.Y, localBounds.Max.Z),
			new Vector3(localBounds.Min.X, localBounds.Max.Y, localBounds.Max.Z),
			new Vector3(localBounds.Max.X, localBounds.Max.Y, localBounds.Max.Z)
		];

		Matrix viewProjection = camera.View * camera.Projection;
		float minX = float.MaxValue;
		float minY = float.MaxValue;
		float maxX = float.MinValue;
		float maxY = float.MinValue;

		foreach (Vector3 corner in corners)
		{
			Vector3 worldCorner = Vector3.Transform(corner, world);
			Vector4 clip = Vector4.Transform(new Vector4(worldCorner, 1f), viewProjection);
			if (clip.W <= 0f)
			{
				return 0;
			}

			float ndcX = clip.X / clip.W;
			float ndcY = clip.Y / clip.W;
			minX = Math.Min(minX, ndcX);
			minY = Math.Min(minY, ndcY);
			maxX = Math.Max(maxX, ndcX);
			maxY = Math.Max(maxY, ndcY);
		}

		float area = (maxX - minX) * (maxY - minY);
		if (area <= 0.0001f)
		{
			return _levels.Length - 1;
		}

		float error = 0.4f / area;
		int level = (int)error;
		return Math.Clamp(level, 0, _levels.Length - 1);
	}

	/// <summary>
	/// Releases the GPU resources used by the terrain patch.
	/// </summary>
	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;

		for (int i = 0; i < _levels.Length; ++i)
		{
			_levels[i]?.Dispose();
			_levels[i] = null;
		}
	}

	private BoundingBox ComputeBounds()
	{
		Vector3 scale = _terrain.Scale;
		int width = _heightField.Columns;
		float[] heights = _heightField.Data;
		Vector3 min = new(float.MaxValue);
		Vector3 max = new(float.MinValue);

		for (int z = _z1; z <= _z2; ++z)
		{
			for (int x = _x1; x <= _x2; ++x)
			{
				float positionX = (x + _xOffset) * scale.X;
				float positionY = heights[z * width + x] * scale.Y;
				float positionZ = (z + _zOffset) * scale.Z;

				if (positionX < min.X)
				{
					min.X = positionX;
				}
				if (positionY < min.Y)
				{
					min.Y = positionY;
				}
				if (positionZ < min.Z)
				{
					min.Z = positionZ;
				}
				if (positionX > max.X)
				{
					max.X = positionX;
				}
				if (positionY > max.Y)
				{
					max.Y = positionY;
				}
				if (positionZ > max.Z)
				{
					max.Z = positionZ;
				}
			}
		}

		return new BoundingBox(min, max);
	}

	private DrModelMeshPart CreateMeshPart(int step)
	{
		int patchWidth;
		int patchHeight;
		if (step == 1)
		{
			patchWidth = _x2 - _x1 + 1;
			patchHeight = _z2 - _z1 + 1;
		}
		else
		{
			patchWidth = (_x2 - _x1) / step + ((_x2 - _x1) % step == 0 ? 0 : 1) + 1;
			patchHeight = (_z2 - _z1) / step + ((_z2 - _z1) % step == 0 ? 0 : 1) + 1;
		}

		if (patchWidth < 2 || patchHeight < 2)
		{
			throw new InvalidOperationException("Terrain patch does not contain enough geometry.");
		}

		if (_skirtScale > 0f)
		{
			patchWidth += 2;
			patchHeight += 2;
		}

		int vertexCount = patchHeight * patchWidth;
		var vertices = new VertexPositionNormalTexture[vertexCount];
		Vector3 scale = _terrain.Scale;
		Vector3 min = new(float.MaxValue);
		Vector3 max = new(float.MinValue);
		float stepXScaled = step * scale.X;
		float stepZScaled = step * scale.Z;
		float skirtHeight = _skirtScale * scale.Y;
		int width = _heightField.Columns;
		int height = _heightField.Rows;
		float[] heights = _heightField.Data;
		int vertexIndex = 0;

		float ComputeHeight(int x, int z)
		{
			return heights[z * width + x] * scale.Y;
		}

		bool zSkirt = _skirtScale > 0f;
		for (int z = _z1; ;)
		{
			bool xSkirt = _skirtScale > 0f;
			for (int x = _x1; ;)
			{
				float positionX = (x + _xOffset) * scale.X;
				float positionY = ComputeHeight(x, z);
				if (xSkirt || zSkirt)
				{
					positionY -= skirtHeight;
				}
				float positionZ = (z + _zOffset) * scale.Z;

				if (!(xSkirt || zSkirt))
				{
					if (positionX < min.X)
					{
						min.X = positionX;
					}
					if (positionY < min.Y)
					{
						min.Y = positionY;
					}
					if (positionZ < min.Z)
					{
						min.Z = positionZ;
					}
					if (positionX > max.X)
					{
						max.X = positionX;
					}
					if (positionY > max.Y)
					{
						max.Y = positionY;
					}
					if (positionZ > max.Z)
					{
						max.Z = positionZ;
					}
				}

				float centerHeight = ComputeHeight(x, z);
				Vector3 p = new(positionX, centerHeight, positionZ);
				Vector3 w = new Vector3(
					x >= step ? positionX - stepXScaled : positionX,
					ComputeHeight(x >= step ? x - step : x, z),
					positionZ) - p;
				Vector3 e = new Vector3(
					x < width - step ? positionX + stepXScaled : positionX,
					ComputeHeight(x < width - step ? x + step : x, z),
					positionZ) - p;
				Vector3 s = new Vector3(
					positionX,
					ComputeHeight(x, z >= step ? z - step : z),
					z >= step ? positionZ - stepZScaled : positionZ) - p;
				Vector3 n = new Vector3(
					positionX,
					ComputeHeight(x, z < height - step ? z + step : z),
					z < height - step ? positionZ + stepZScaled : positionZ) - p;
				Vector3 normal = -(
					Vector3.Cross(n, w)
					+ Vector3.Cross(w, s)
					+ Vector3.Cross(e, n)
					+ Vector3.Cross(s, e));
				if (normal.LengthSquared() > 0f)
				{
					normal.Normalize();
				}
				else
				{
					normal = Vector3.Up;
				}

				float u = (float)x / (width - 1);
				float v = 1f - (float)z / (height - 1);
				if (xSkirt)
				{
					float offset = _skirtScale / width;
					u = x == _x1 ? u - offset : u + offset;
				}
				else if (zSkirt)
				{
					float offset = _skirtScale / height;
					v = z == _z1 ? v - offset : v + offset;
				}

				vertices[vertexIndex++] = new VertexPositionNormalTexture(
					new Vector3(positionX, positionY, positionZ),
					normal,
					new Vector2(u, v));

				if (x == _x2)
				{
					if (_skirtScale == 0f || xSkirt)
					{
						break;
					}

					xSkirt = true;
				}
				else if (xSkirt)
				{
					xSkirt = false;
				}
				else
				{
					x = Math.Min(x + step, _x2);
				}
			}

			if (z == _z2)
			{
				if (_skirtScale == 0f || zSkirt)
				{
					break;
				}

				zSkirt = true;
			}
			else if (zSkirt)
			{
				zSkirt = false;
			}
			else
			{
				z = Math.Min(z + step, _z2);
			}
		}

		int[] indices = new int[(patchWidth - 1) * (patchHeight - 1) * 6];
		int index = 0;
		for (int iz = 0; iz < patchHeight - 1; ++iz)
		{
			int rowStart = iz * patchWidth;
			int nextRowStart = rowStart + patchWidth;
			for (int ix = 0; ix < patchWidth - 1; ++ix)
			{
				int a = rowStart + ix;
				int b = a + 1;
				int c = nextRowStart + ix;
				int d = c + 1;

				indices[index++] = a;
				indices[index++] = b;
				indices[index++] = c;
				indices[index++] = b;
				indices[index++] = d;
				indices[index++] = c;
			}
		}

		GraphicsDevice device = Nrs.GraphicsDevice;
		var vertexBuffer = new VertexBuffer(
			device,
			typeof(VertexPositionNormalTexture),
			vertices.Length,
			BufferUsage.WriteOnly);
		vertexBuffer.SetData(vertices);

		var indexBuffer = new IndexBuffer(
			device,
			IndexElementSize.ThirtyTwoBits,
			indices.Length,
			BufferUsage.WriteOnly);
		indexBuffer.SetData(indices);

		Vector3 center = (min + max) * 0.5f;
		float radius = 0f;
		foreach (VertexPositionNormalTexture vertex in vertices)
		{
			float distanceSquared = Vector3.DistanceSquared(vertex.Position, center);
			if (distanceSquared > radius)
			{
				radius = distanceSquared;
			}
		}

		return new DrModelMeshPart
		{
			VertexBuffer = vertexBuffer,
			IndexBuffer = indexBuffer,
			VertexDeclaration = VertexPositionNormalTexture.VertexDeclaration,
			PrimitiveType = PrimitiveType.TriangleList,
			VertexOffset = 0,
			StartIndex = 0,
			PrimitiveCount = indices.Length / 3,
			NumVertices = vertices.Length,
			BoundingSphere = new BoundingSphere(center, MathF.Sqrt(radius))
		};
	}
}
