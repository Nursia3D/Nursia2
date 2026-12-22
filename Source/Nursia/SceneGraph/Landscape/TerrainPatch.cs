using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Graphics;

namespace Nursia.SceneGraph.Landscape;

/// <summary>
/// One square patch of a terrain. Patches tile the height field on shared sample indices,
/// so neighbouring patches of different LOD always meet at identical coordinates and only
/// need skirts to cover the gaps between their different edge tessellations.
/// </summary>
public sealed class TerrainPatch : IDisposable
{
	private const float LodLevelSize = 0.5f;

	private readonly TerrainNode _terrain;
	private DrModelMeshPart[]? _lods;

	internal TerrainPatch(
		TerrainNode terrain,
		int index,
		int row,
		int column,
		int x1,
		int z1,
		int x2,
		int z2)
	{
		ArgumentNullException.ThrowIfNull(terrain);

		_terrain = terrain;
		Index = index;
		Row = row;
		Column = column;
		SampleX1 = x1;
		SampleZ1 = z1;
		SampleX2 = x2;
		SampleZ2 = z2;

		Bounds = ComputeBounds();
		BoundingSphere = ComputeBoundingSphere(Bounds);
	}

	/// <summary>
	/// Gets the index of the patch in the terrain patch list.
	/// </summary>
	public int Index { get; }

	/// <summary>
	/// Gets the row of the patch within the terrain patch grid.
	/// </summary>
	public int Row { get; }

	/// <summary>
	/// Gets the column of the patch within the terrain patch grid.
	/// </summary>
	public int Column { get; }

	/// <summary>
	/// Gets the inclusive first height field column owned by this patch.
	/// </summary>
	public int SampleX1 { get; }

	/// <summary>
	/// Gets the inclusive first height field row owned by this patch.
	/// </summary>
	public int SampleZ1 { get; }

	/// <summary>
	/// Gets the inclusive last height field column owned by this patch.
	/// </summary>
	public int SampleX2 { get; }

	/// <summary>
	/// Gets the inclusive last height field row owned by this patch.
	/// </summary>
	public int SampleZ2 { get; }

	/// <summary>
	/// Gets the local bounding box of the patch surface, excluding skirt vertices.
	/// </summary>
	public BoundingBox Bounds { get; }

	/// <summary>
	/// Gets the bounding sphere enclosing <see cref="Bounds"/>.
	/// </summary>
	public BoundingSphere BoundingSphere { get; }

	/// <summary>
	/// Gets the generated LOD mesh parts indexed by detail level. Empty until
	/// <see cref="GenerateLods"/> has been called.
	/// </summary>
	public IReadOnlyList<DrModelMeshPart> Lods => _lods ?? Array.Empty<DrModelMeshPart>();

	/// <summary>
	/// Generates every LOD level for this patch and uploads its vertex/index buffers.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// LOD levels have already been generated for this patch.
	/// </exception>
	public void GenerateLods()
	{
		if (_lods is not null)
		{
			throw new InvalidOperationException("LOD levels have already been generated for this patch.");
		}

		int detailLevels = _terrain.DetailLevels;
		var lods = new DrModelMeshPart[detailLevels];
		for (int level = 0; level < detailLevels; ++level)
		{
			var mesh = GenerateMeshData(level);
			lods[level] = CreateMeshPart(mesh.Vertices, mesh.Indices);
		}

		_lods = lods;
	}

	/// <summary>
	/// Builds the CPU vertex and index data for one LOD level.
	/// </summary>
	internal (
		int Step,
		int Columns,
		int Rows,
		bool HasSkirt,
		VertexPositionNormalTexture[] Vertices,
		int[] Indices) GenerateMeshData(int level)
	{
		if (level < 0 || level >= _terrain.DetailLevels)
		{
			throw new ArgumentOutOfRangeException(nameof(level), level, "Invalid terrain LOD level.");
		}

		HeightField heightField = _terrain.HeightField;
		Vector3 scale = _terrain.Scale;
		int step = 1 << level;
		int x1 = SampleX1;
		int z1 = SampleZ1;
		int x2 = SampleX2;
		int z2 = SampleZ2;
		bool hasSkirt = _terrain.SkirtScale > 0f;

		int baseColumns = CeilDivide(x2 - x1, step) + 1;
		int baseRows = CeilDivide(z2 - z1, step) + 1;
		int columns = baseColumns + (hasSkirt ? 2 : 0);
		int rows = baseRows + (hasSkirt ? 2 : 0);

		float halfWidth = (heightField.Columns - 1) * 0.5f;
		float halfHeight = (heightField.Rows - 1) * 0.5f;
		float skirtDepth = _terrain.SkirtScale * scale.Y;
		int vertexCount = columns * rows;
		var vertices = new VertexPositionNormalTexture[vertexCount];
		int vertexIndex = 0;

		int z = z1;
		bool zSkirt = hasSkirt;
		while (true)
		{
			int x = x1;
			bool xSkirt = hasSkirt;
			while (true)
			{
				float positionX = (x - halfWidth) * scale.X;
				float positionZ = (z - halfHeight) * scale.Z;
				float positionY = heightField[x, z] * scale.Y;
				if (xSkirt || zSkirt)
				{
					positionY -= skirtDepth;
				}

				float u = (float)x / (heightField.Columns - 1);
				float v = 1f - (float)z / (heightField.Rows - 1);
				vertices[vertexIndex++] = new VertexPositionNormalTexture(
					new Vector3(positionX, positionY, positionZ),
					ComputeNormal(heightField, x, z, scale),
					new Vector2(u, v));

				if (x == x2)
				{
					if (!hasSkirt || xSkirt)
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
					x = Math.Min(x + step, x2);
				}
			}

			if (z == z2)
			{
				if (!hasSkirt || zSkirt)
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
				z = Math.Min(z + step, z2);
			}
		}

		int[] indices = BuildTriangleListIndices(columns, rows);
		return (step, columns, rows, hasSkirt, vertices, indices);
	}

	/// <summary>
	/// Selects the LOD level for this patch using the camera and the patch's local bounds.
	/// </summary>
	/// <param name="camera">The camera used for the selection.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="camera"/> is <see langword="null"/>.
	/// </exception>
	public int SelectLod(Camera camera)
	{
		ArgumentNullException.ThrowIfNull(camera);
		return SelectLod(Bounds, camera.Position, camera.FieldOfView, _terrain.DetailLevels);
	}

	internal int SelectLod(Camera camera, Matrix world)
	{
		ArgumentNullException.ThrowIfNull(camera);

		if (world == Matrix.Identity)
		{
			return SelectLod(camera);
		}

		Vector3 min = new(float.PositiveInfinity);
		Vector3 max = new(float.NegativeInfinity);
		foreach (Vector3 corner in GetBoundsCorners(Bounds))
		{
			Vector3 transformed = Vector3.Transform(corner, world);
			min = Vector3.Min(min, transformed);
			max = Vector3.Max(max, transformed);
		}

		return SelectLod(new BoundingBox(min, max), camera.Position, camera.FieldOfView, _terrain.DetailLevels);
	}

	/// <summary>
	/// Returns the mesh part for the given LOD level.
	/// </summary>
	/// <param name="level">The detail level index.</param>
	/// <exception cref="InvalidOperationException">
	/// LOD levels have not been generated for this patch.
	/// </exception>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="level"/> is outside the supported detail level range.
	/// </exception>
	public DrModelMeshPart GetMeshPart(int level)
	{
		if (_lods is null)
		{
			throw new InvalidOperationException("LOD levels have not been generated for this patch.");
		}

		if (level < 0 || level >= _lods.Length)
		{
			throw new ArgumentOutOfRangeException(nameof(level), level, "Invalid terrain LOD level.");
		}

		return _lods[level];
	}

	/// <summary>
	/// Selects the appropriate LOD for the camera and returns its mesh part.
	/// </summary>
	/// <param name="camera">The camera used for the selection.</param>
	public DrModelMeshPart SelectMeshPart(Camera camera) => GetMeshPart(SelectLod(camera));

	/// <summary>
	/// Selects a LOD level from a bounding box and camera parameters using a screen-space
	/// size metric.
	/// </summary>
	/// <param name="bounds">The bounds of the patch.</param>
	/// <param name="cameraPosition">The world-space camera position.</param>
	/// <param name="fieldOfView">The vertical field of view in radians.</param>
	/// <param name="detailLevels">The number of detail levels.</param>
	public static int SelectLod(
		BoundingBox bounds,
		Vector3 cameraPosition,
		float fieldOfView,
		int detailLevels)
	{
		if (detailLevels < 1)
		{
			throw new ArgumentOutOfRangeException(nameof(detailLevels), detailLevels, "Detail levels must be at least 1.");
		}

		if (!float.IsFinite(fieldOfView) || fieldOfView <= 0f || fieldOfView >= MathHelper.Pi)
		{
			throw new ArgumentOutOfRangeException(nameof(fieldOfView), fieldOfView, "Field of view must be in the range (0, Pi).");
		}

		if (detailLevels == 1)
		{
			return 0;
		}

		Vector3 size = bounds.Max - bounds.Min;
		float radius = size.Length() * 0.5f;
		Vector3 center = (bounds.Min + bounds.Max) * 0.5f;
		float distance = Vector3.Distance(center, cameraPosition);
		if (distance <= 0f)
		{
			return 0;
		}

		float screenSpaceSize = radius / distance / MathF.Tan(fieldOfView * 0.5f);
		for (int level = detailLevels - 1; level >= 0; --level)
		{
			float maxScreenSpaceSize = MathF.Pow(LodLevelSize, level + 1);
			if (screenSpaceSize <= maxScreenSpaceSize)
			{
				return level;
			}
		}

		return 0;
	}

	/// <summary>
	/// Releases the GPU resources used by the terrain patch.
	/// </summary>
	public void Dispose()
	{
		if (_lods is not null)
		{
			foreach (DrModelMeshPart lod in _lods)
			{
				lod.VertexBuffer?.Dispose();
				lod.IndexBuffer?.Dispose();
			}

			_lods = null;
		}
	}

	private BoundingBox ComputeBounds()
	{
		HeightField heightField = _terrain.HeightField;
		Vector3 scale = _terrain.Scale;
		float halfWidth = (heightField.Columns - 1) * 0.5f;
		float halfHeight = (heightField.Rows - 1) * 0.5f;
		float minY = float.PositiveInfinity;
		float maxY = float.NegativeInfinity;

		for (int z = SampleZ1; z <= SampleZ2; ++z)
		{
			for (int x = SampleX1; x <= SampleX2; ++x)
			{
				float height = heightField[x, z] * scale.Y;
				minY = MathF.Min(minY, height);
				maxY = MathF.Max(maxY, height);
			}
		}

		return new BoundingBox(
			new Vector3((SampleX1 - halfWidth) * scale.X, minY, (SampleZ1 - halfHeight) * scale.Z),
			new Vector3((SampleX2 - halfWidth) * scale.X, maxY, (SampleZ2 - halfHeight) * scale.Z));
	}

	private static Vector3 ComputeNormal(HeightField heightField, int sampleX, int sampleZ, Vector3 scale)
	{
		int leftX = Math.Max(0, sampleX - 1);
		int rightX = Math.Min(heightField.Columns - 1, sampleX + 1);
		int upZ = Math.Max(0, sampleZ - 1);
		int downZ = Math.Min(heightField.Rows - 1, sampleZ + 1);

		float dx = (heightField[rightX, sampleZ] - heightField[leftX, sampleZ]) * scale.Y /
			MathF.Max((rightX - leftX) * scale.X, scale.X);
		float dz = (heightField[sampleX, downZ] - heightField[sampleX, upZ]) * scale.Y /
			MathF.Max((downZ - upZ) * scale.Z, scale.Z);
		return Vector3.Normalize(new Vector3(-dx, 1f, -dz));
	}

	private static int[] BuildTriangleListIndices(int columns, int rows)
	{
		int[] indices = new int[(columns - 1) * (rows - 1) * 6];
		int index = 0;

		for (int row = 0; row < rows - 1; ++row)
		{
			for (int column = 0; column < columns - 1; ++column)
			{
				int topLeft = row * columns + column;
				int topRight = topLeft + 1;
				int bottomLeft = (row + 1) * columns + column;
				int bottomRight = bottomLeft + 1;

				indices[index++] = topLeft;
				indices[index++] = topRight;
				indices[index++] = bottomRight;
				indices[index++] = topLeft;
				indices[index++] = bottomRight;
				indices[index++] = bottomLeft;
			}
		}

		return indices;
	}

	private DrModelMeshPart CreateMeshPart(VertexPositionNormalTexture[] vertices, int[] indices)
	{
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

		return new DrModelMeshPart
		{
			VertexBuffer = vertexBuffer,
			IndexBuffer = indexBuffer,
			VertexDeclaration = VertexPositionNormalTexture.VertexDeclaration,
			NumVertices = vertices.Length,
			PrimitiveCount = indices.Length / 3,
			PrimitiveType = PrimitiveType.TriangleList,
			StartIndex = 0,
			VertexOffset = 0,
			BoundingSphere = BoundingSphere
		};
	}

	private static BoundingSphere ComputeBoundingSphere(BoundingBox bounds)
	{
		Vector3 center = (bounds.Min + bounds.Max) * 0.5f;
		float radius = Vector3.Distance(bounds.Min, bounds.Max) * 0.5f;
		return new BoundingSphere(center, radius);
	}

	private static IEnumerable<Vector3> GetBoundsCorners(BoundingBox bounds)
	{
		yield return new Vector3(bounds.Min.X, bounds.Min.Y, bounds.Min.Z);
		yield return new Vector3(bounds.Max.X, bounds.Min.Y, bounds.Min.Z);
		yield return new Vector3(bounds.Min.X, bounds.Max.Y, bounds.Min.Z);
		yield return new Vector3(bounds.Max.X, bounds.Max.Y, bounds.Min.Z);
		yield return new Vector3(bounds.Min.X, bounds.Min.Y, bounds.Max.Z);
		yield return new Vector3(bounds.Max.X, bounds.Min.Y, bounds.Max.Z);
		yield return new Vector3(bounds.Min.X, bounds.Max.Y, bounds.Max.Z);
		yield return new Vector3(bounds.Max.X, bounds.Max.Y, bounds.Max.Z);
	}

	private static int CeilDivide(int value, int divisor) =>
		value / divisor + (value % divisor == 0 ? 0 : 1);
}
