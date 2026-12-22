using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Graphics;
using Nursia.SceneGraph.Landscape;
using Xunit;

namespace Nursia.Tests;

public sealed class TerrainPatchTests
{
	private const float SlopeX = 0.01f;
	private const float SlopeZ = -0.005f;

	[Fact]
	public void LodLevels_ProduceExpectedTopology()
	{
		var heightField = CreateHeightField(17, 17, (x, z) => 0.5f);
		var terrain = new TerrainNode(heightField, Vector3.One, patchSize: 32, detailLevels: 3, skirtScale: 0.1f);
		TerrainPatch patch = Assert.Single(terrain.Patches);

		var cases = new (int Level, int Step, int BaseColumns, int Columns, int Rows)[]
		{
			(0, 1, 17, 19, 19),
			(1, 2, 9, 11, 11),
			(2, 4, 5, 7, 7)
		};

		foreach (var (level, step, baseColumns, columns, rows) in cases)
		{
			var mesh = patch.GenerateMeshData(level);

			Assert.Equal(step, mesh.Step);
			Assert.Equal(columns, mesh.Columns);
			Assert.Equal(rows, mesh.Rows);
			Assert.True(mesh.HasSkirt);
			Assert.Equal(columns * rows, mesh.Vertices.Length);
			Assert.Equal((columns - 1) * (rows - 1) * 6, mesh.Indices.Length);
			Assert.Equal(baseColumns + 2, columns);
		}

		var noSkirtTerrain = new TerrainNode(heightField, Vector3.One, detailLevels: 1, skirtScale: 0f);
		var noSkirtPatch = Assert.Single(noSkirtTerrain.Patches);
		var level0 = noSkirtPatch.GenerateMeshData(0);
		Assert.False(level0.HasSkirt);
		Assert.Equal(17, level0.Columns);
		Assert.Equal(17, level0.Rows);
		Assert.Equal(289, level0.Vertices.Length);
		Assert.Equal(16 * 16 * 6, level0.Indices.Length);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	[InlineData(2)]
	public void VertexPositions_MatchHeightFieldAndCenteredCoordinates(int level)
	{
		var heightField = CreateHeightField(33, 33, (x, z) => 0.2f + 0.01f * x + 0.02f * z);
		var scale = new Vector3(4f, 100f, 4f);
		var terrain = new TerrainNode(heightField, scale, detailLevels: 3, skirtScale: 0.1f);
		TerrainPatch patch = Assert.Single(terrain.Patches);
		var mesh = patch.GenerateMeshData(level);

		int step = 1 << level;
		int spanX = patch.SampleX2 - patch.SampleX1;
		int spanZ = patch.SampleZ2 - patch.SampleZ1;
		float skirtDepth = 0.1f * scale.Y;
		float halfWidth = (heightField.Columns - 1) * 0.5f;
		float halfHeight = (heightField.Rows - 1) * 0.5f;

		for (int row = 0; row < mesh.Rows; ++row)
		{
			for (int col = 0; col < mesh.Columns; ++col)
			{
				int sampleX = patch.SampleX1 + Math.Min(Math.Max(0, (col - 1) * step), spanX);
				int sampleZ = patch.SampleZ1 + Math.Min(Math.Max(0, (row - 1) * step), spanZ);
				bool onSkirtRing = col == 0 || col == mesh.Columns - 1 || row == 0 || row == mesh.Rows - 1;
				float expectedY = heightField[sampleX, sampleZ] * scale.Y;
				if (onSkirtRing)
				{
					expectedY -= skirtDepth;
				}

				var expectedPosition = new Vector3(
					(sampleX - halfWidth) * scale.X,
					expectedY,
					(sampleZ - halfHeight) * scale.Z);
				VertexPositionNormalTexture vertex = mesh.Vertices[row * mesh.Columns + col];

				Assert.Equal(expectedPosition.X, vertex.Position.X, 4);
				Assert.Equal(expectedPosition.Y, vertex.Position.Y, 4);
				Assert.Equal(expectedPosition.Z, vertex.Position.Z, 4);
				Assert.Equal((float)sampleX / (heightField.Columns - 1), vertex.TextureCoordinate.X, 4);
				Assert.Equal(1f - (float)sampleZ / (heightField.Rows - 1), vertex.TextureCoordinate.Y, 4);
				Assert.Equal(1f, vertex.Normal.Length(), 4);
				Assert.True(vertex.Normal.Y > 0f);
			}
		}
	}

	[Fact]
	public void Normals_MatchPlanarHeightFieldGradient()
	{
		var scale = new Vector3(4f, 100f, 4f);
		var heightField = CreateHeightField(17, 17, (x, z) => 0.4f + SlopeX * x + SlopeZ * z);
		var terrain = new TerrainNode(heightField, scale, detailLevels: 3);
		TerrainPatch patch = Assert.Single(terrain.Patches);
		var expectedNormal = Vector3.Normalize(new Vector3(
			-SlopeX * scale.Y / scale.X,
			1f,
			-SlopeZ * scale.Y / scale.Z));

		for (int level = 0; level < terrain.DetailLevels; ++level)
		{
			var mesh = patch.GenerateMeshData(level);
			foreach (VertexPositionNormalTexture vertex in mesh.Vertices)
			{
				Assert.Equal(expectedNormal.X, vertex.Normal.X, 4);
				Assert.Equal(expectedNormal.Y, vertex.Normal.Y, 4);
				Assert.Equal(expectedNormal.Z, vertex.Normal.Z, 4);
				Assert.Equal(1f, vertex.Normal.Length(), 4);
			}
		}
	}

	[Fact]
	public void Indices_AreValidWithUpwardWinding()
	{
		var heightField = CreateHeightField(17, 17, (x, z) => 0.4f + SlopeX * x + SlopeZ * z);
		var terrain = new TerrainNode(heightField, Vector3.One, detailLevels: 3, skirtScale: 0f);
		TerrainPatch patch = Assert.Single(terrain.Patches);
		var mesh = patch.GenerateMeshData(0);

		Assert.Equal(0, mesh.Indices[0]);
		Assert.Equal(1, mesh.Indices[1]);
		Assert.Equal(18, mesh.Indices[2]);
		Assert.Equal(0, mesh.Indices[3]);
		Assert.Equal(18, mesh.Indices[4]);
		Assert.Equal(17, mesh.Indices[5]);

		foreach (int index in mesh.Indices)
		{
			Assert.InRange(index, 0, mesh.Vertices.Length - 1);
		}

		for (int i = 0; i < mesh.Indices.Length; i += 3)
		{
			Vector3 v0 = mesh.Vertices[mesh.Indices[i]].Position;
			Vector3 v1 = mesh.Vertices[mesh.Indices[i + 1]].Position;
			Vector3 v2 = mesh.Vertices[mesh.Indices[i + 2]].Position;
			Vector3 cross = Vector3.Cross(v1 - v0, v2 - v0);

			Assert.True(cross.Y < 0f, $"Triangle {i / 3} does not have front-face winding for MonoGame.");
		}
	}

	[Fact]
	public void Skirts_ExtendBelowEdgesAndFaceOutward()
	{
		var scale = new Vector3(4f, 100f, 4f);
		var heightField = CreateHeightField(17, 17, (x, z) => 0.5f);
		var terrain = new TerrainNode(heightField, scale, skirtScale: 0.1f);
		TerrainPatch patch = Assert.Single(terrain.Patches);
		var mesh = patch.GenerateMeshData(0);

		float surfaceY = 0.5f * scale.Y;
		float skirtDepth = 0.1f * scale.Y;
		Assert.Equal(surfaceY - skirtDepth, mesh.Vertices[0].Position.Y, 4);
		Assert.Equal(surfaceY - skirtDepth, mesh.Vertices[1].Position.Y, 4);
		Assert.Equal(surfaceY, mesh.Vertices[mesh.Columns + 1].Position.Y, 4);

		Vector3 center = (patch.Bounds.Min + patch.Bounds.Max) * 0.5f;
		int nonDegenerateTriangles = 0;
		for (int i = 0; i < mesh.Indices.Length; i += 3)
		{
			Vector3 v0 = mesh.Vertices[mesh.Indices[i]].Position;
			Vector3 v1 = mesh.Vertices[mesh.Indices[i + 1]].Position;
			Vector3 v2 = mesh.Vertices[mesh.Indices[i + 2]].Position;
			Vector3 cross = Vector3.Cross(v1 - v0, v2 - v0);

			if (cross.LengthSquared() < 1e-6f)
			{
				continue;
			}

			nonDegenerateTriangles++;
			if (v0.Y < surfaceY - 1e-3f || v1.Y < surfaceY - 1e-3f || v2.Y < surfaceY - 1e-3f)
			{
				Vector3 centroid = (v0 + v1 + v2) / 3f;
				var outward = new Vector3(centroid.X - center.X, 0f, centroid.Z - center.Z);

				Assert.InRange(MathF.Abs(cross.Y), 0f, 1e-3f);
				Assert.True(Vector3.Dot(cross, outward) < 0f, $"Skirt triangle {i / 3} faces inward.");
			}
			else
			{
				Assert.True(cross.Y < 0f, $"Surface triangle {i / 3} does not face up.");
			}
		}

		Assert.Equal((mesh.Columns - 1) * (mesh.Rows - 1) * 2 - 8, nonDegenerateTriangles);
	}

	[Fact]
	public void PartialPatch_ClampsFinalEdges()
	{
		var heightField = CreateHeightField(17, 17, (x, z) => 0.3f);
		var scale = new Vector3(4f, 100f, 4f);
		var terrain = new TerrainNode(heightField, scale, patchSize: 10, detailLevels: 3);
		Assert.Equal(4, terrain.Patches.Count);
		TerrainPatch patch = terrain.Patches[1];

		Assert.Equal(10, patch.SampleX1);
		Assert.Equal(16, patch.SampleX2);
		Assert.Equal(0, patch.SampleZ1);
		Assert.Equal(10, patch.SampleZ2);

		var mesh = patch.GenerateMeshData(2);
		Assert.Equal(5, mesh.Columns);
		Assert.Equal(6, mesh.Rows);
		Assert.Equal(30, mesh.Vertices.Length);
		Assert.Equal(4 * 5 * 6, mesh.Indices.Length);

		float halfWidth = (heightField.Columns - 1) * 0.5f;
		float halfHeight = (heightField.Rows - 1) * 0.5f;
		Assert.Equal((10 - halfWidth) * scale.X, mesh.Vertices[mesh.Columns + 1].Position.X, 4);
		Assert.Equal((14 - halfWidth) * scale.X, mesh.Vertices[mesh.Columns + 2].Position.X, 4);
		Assert.Equal((16 - halfWidth) * scale.X, mesh.Vertices[mesh.Columns + 3].Position.X, 4);

		VertexPositionNormalTexture lastBaseVertex = mesh.Vertices[(mesh.Rows - 2) * mesh.Columns + 3];
		Assert.Equal((16 - halfWidth) * scale.X, lastBaseVertex.Position.X, 4);
		Assert.Equal((10 - halfHeight) * scale.Z, lastBaseVertex.Position.Z, 4);
	}

	[Fact]
	public void Generate_ValidatesInput()
	{
		var heightField = CreateHeightField(17, 17, (x, z) => 0.3f);
		var terrain = new TerrainNode(heightField, Vector3.One);
		TerrainPatch patch = Assert.Single(terrain.Patches);

		Assert.Throws<ArgumentOutOfRangeException>(() => patch.GenerateMeshData(-1));
		Assert.Throws<ArgumentOutOfRangeException>(() => patch.GenerateMeshData(terrain.DetailLevels));
		Assert.Throws<InvalidOperationException>(() => patch.GetMeshPart(0));
		Assert.Throws<InvalidOperationException>(() => patch.SelectMeshPart(new Camera()));
		Assert.Throws<ArgumentNullException>(() => patch.SelectLod(null!));
	}

	[Fact]
	public void SelectLod_UsesScreenSpaceSize()
	{
		var bounds = new BoundingBox(new Vector3(-1f), new Vector3(1f));
		const float fov = MathHelper.PiOver2;

		Assert.Equal(0, TerrainPatch.SelectLod(bounds, new Vector3(0f, 0f, 5f), fov, 3));
		Assert.Equal(1, TerrainPatch.SelectLod(bounds, new Vector3(0f, 0f, 10f), fov, 3));
		Assert.Equal(2, TerrainPatch.SelectLod(bounds, new Vector3(0f, 0f, 20f), fov, 3));
	}

	[Fact]
	public void SelectLod_SingleDetailLevelAlwaysReturnsZero()
	{
		var bounds = new BoundingBox(new Vector3(-0.01f), new Vector3(0.01f));
		const float fov = MathHelper.PiOver2;

		Assert.Equal(0, TerrainPatch.SelectLod(bounds, Vector3.Zero, fov, 1));
		Assert.Throws<ArgumentOutOfRangeException>(() => TerrainPatch.SelectLod(bounds, Vector3.Zero, fov, 0));
	}

	[Fact]
	public void SelectLod_CameraOverload_RefinesNearPatches()
	{
		var heightField = CreateHeightField(65, 65, (x, z) => 0.3f + 0.002f * x + 0.0015f * z);
		var terrain = new TerrainNode(heightField, new Vector3(4f, 100f, 4f));
		TerrainPatch patch = terrain.Patches[0];
		Vector3 center = (patch.Bounds.Min + patch.Bounds.Max) * 0.5f;
		var camera = new Camera
		{
			Position = center + new Vector3(0f, 50f, 200f),
			Yaw = 0f,
			Pitch = 0f
		};
		int nearLod = patch.SelectLod(camera);

		camera.Position = center + new Vector3(0f, 50f, 100000f);
		int farLod = patch.SelectLod(camera);

		Assert.InRange(nearLod, 0, terrain.DetailLevels - 1);
		Assert.Equal(terrain.DetailLevels - 1, farLod);
		Assert.True(nearLod < farLod, $"Expected near LOD {nearLod} to be finer than far LOD {farLod}.");
	}

	private static HeightField CreateHeightField(int columns, int rows, Func<int, int, float> height)
	{
		var heightField = new HeightField(columns, rows);
		for (int z = 0; z < rows; ++z)
		{
			for (int x = 0; x < columns; ++x)
			{
				heightField[x, z] = height(x, z);
			}
		}

		return heightField;
	}
}
