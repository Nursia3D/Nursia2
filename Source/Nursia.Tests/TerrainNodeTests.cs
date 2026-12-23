using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Materials;
using Nursia.SceneGraph;
using Nursia.SceneGraph.Landscape;
using Xunit;

namespace Nursia.Tests;

public sealed class TerrainNodeTests
{
	[Fact]
	public void Constructor_WithNullHeightField_Throws()
	{
		Assert.Throws<ArgumentNullException>(() => new TerrainNode(null!));
	}

	[Fact]
	public void Constructor_WithInvalidSettings_Throws()
	{
		var heightField = new HeightField(2, 2);

		Assert.Throws<ArgumentOutOfRangeException>(() => new TerrainNode(heightField, Vector3.One, 0));
		Assert.Throws<ArgumentOutOfRangeException>(() => new TerrainNode(heightField, Vector3.One, 1, 0));
		Assert.Throws<ArgumentOutOfRangeException>(() => new TerrainNode(heightField, Vector3.One, 1, 17));
		Assert.Throws<ArgumentOutOfRangeException>(() => new TerrainNode(heightField, Vector3.One, 1, 1, -1f));
		Assert.Throws<ArgumentOutOfRangeException>(() => new TerrainNode(heightField, Vector3.One, 1, 1, float.NaN));
	}

	[Fact]
	public void Constructor_HasReferenceDefaults()
	{
		var terrain = new TerrainNode(new HeightField(2, 2));

		Assert.Equal(32, TerrainNode.DefaultPatchSize);
		Assert.Equal(3, TerrainNode.DefaultDetailLevels);
		Assert.Equal(0.1f, TerrainNode.DefaultSkirtScale);
		Assert.Equal(TerrainNode.DefaultDetailLevels, terrain.DetailLevels);
		Assert.Equal(TerrainNode.DefaultSkirtScale, terrain.SkirtScale);
	}

	[Fact]
	public void TerrainNode_CreatesPatchGrid()
	{
		var heightField = new HeightField(5, 5);
		var terrain = new TerrainNode(heightField, Vector3.One, patchSize: 2);

		Assert.Equal(SceneNodeFlags.Renderable, terrain.Flags);
		Assert.Equal(4, terrain.Patches.Count);
		Assert.Equal((0, 0, 2, 2), (
			terrain.Patches[0].SampleX1,
			terrain.Patches[0].SampleZ1,
			terrain.Patches[0].SampleX2,
			terrain.Patches[0].SampleZ2));
		Assert.Equal(0, terrain.Patches[0].Index);
		Assert.Equal(0, terrain.Patches[0].Row);
		Assert.Equal(0, terrain.Patches[0].Column);
		Assert.Equal(1, terrain.Patches[3].Row);
		Assert.Equal(1, terrain.Patches[3].Column);
		Assert.Equal(3, terrain.Patches[3].Index);
	}

	[Fact]
	public void TerrainNode_PartialPatchesCoverRemainder()
	{
		var heightField = new HeightField(33, 33);
		var terrain = new TerrainNode(heightField, Vector3.One, patchSize: 20);

		Assert.Equal(4, terrain.Patches.Count);
		Assert.Equal((20, 0, 32, 20), (
			terrain.Patches[1].SampleX1,
			terrain.Patches[1].SampleZ1,
			terrain.Patches[1].SampleX2,
			terrain.Patches[1].SampleZ2));
		Assert.Equal((0, 20, 20, 32), (
			terrain.Patches[2].SampleX1,
			terrain.Patches[2].SampleZ1,
			terrain.Patches[2].SampleX2,
			terrain.Patches[2].SampleZ2));
	}

	[Fact]
	public void TerrainNode_Bounds_ExcludeSkirtsAndCoverHeightField()
	{
		var heightField = new HeightField(5, 5);
		var terrain = new TerrainNode(heightField, new Vector3(2f, 100f, 4f), patchSize: 4, detailLevels: 3, skirtScale: 0.2f);

		Assert.Equal(-4f, terrain.Bounds.Min.X, 4);
		Assert.Equal(4f, terrain.Bounds.Max.X, 4);
		Assert.Equal(-8f, terrain.Bounds.Min.Z, 4);
		Assert.Equal(8f, terrain.Bounds.Max.Z, 4);
		Assert.Equal(0f, terrain.Bounds.Min.Y, 4);
		Assert.Equal(0f, terrain.Bounds.Max.Y, 4);
	}

	[Fact]
	public void TerrainNode_LodsAreGeneratedLazily()
	{
		var terrain = new TerrainNode(new HeightField(5, 5), Vector3.One, patchSize: 4, detailLevels: 3);
		TerrainPatch patch = Assert.Single(terrain.Patches);

		Assert.Equal(3, terrain.DetailLevels);
		Assert.Empty(patch.Lods);
		Assert.Throws<InvalidOperationException>(() => patch.GetMeshPart(0));
	}

	[Fact]
	public void GetHeight_FlatTerrain_AppliesScaleAndTransform()
	{
		var heightField = new HeightField(2, 2);
		heightField[0, 0] = 1f;
		heightField[1, 0] = 2f;
		heightField[0, 1] = 3f;
		heightField[1, 1] = 4f;

		var terrain = new TerrainNode(heightField, new Vector3(1f, 2f, 1f))
		{
			LocalTransform = Matrix.CreateTranslation(10f, 0f, 0f)
		};

		Assert.Equal(5f, terrain.GetHeight(10f, 0f), 4);
		Assert.Equal(8f, terrain.GetHeight(100f, 100f), 4);
	}

	[Fact]
	public void GetHeight_AppliesWorldScale()
	{
		var heightField = new HeightField(2, 2);
		heightField[0, 0] = 2f;
		heightField[1, 0] = 2f;
		heightField[0, 1] = 2f;
		heightField[1, 1] = 2f;

		var terrain = new TerrainNode(heightField, new Vector3(1f, 2f, 1f))
		{
			LocalTransform = Matrix.CreateScale(1f, 3f, 1f)
		};

		Assert.Equal(12f, terrain.GetHeight(0f, 0f), 4);
	}

	[Fact]
	public void TerrainLayer_HasDefaults()
	{
		var layer = new TerrainLayer();

		Assert.Null(layer.Texture);
		Assert.Equal(Vector2.One, layer.Repeat);
		Assert.Equal(new Vector4(1f, 0f, 0f, 0f), layer.BlendMask);
		Assert.Equal(Vector4.One, layer.Tint);
	}

	[Fact]
	public void TerrainLayer_HasTexturePropertyTypes()
	{
		Assert.Equal(typeof(Texture2D), typeof(TerrainLayer).GetProperty(nameof(TerrainLayer.Texture))!.PropertyType);
		Assert.Equal(typeof(Vector2), typeof(TerrainLayer).GetProperty(nameof(TerrainLayer.Repeat))!.PropertyType);
		Assert.Equal(typeof(Vector4), typeof(TerrainLayer).GetProperty(nameof(TerrainLayer.BlendMask))!.PropertyType);
		Assert.Equal(typeof(Vector4), typeof(TerrainLayer).GetProperty(nameof(TerrainLayer.Tint))!.PropertyType);
	}

	[Fact]
	public void TerrainNode_HasSplatTextureAndGenerateLods()
	{
		var terrain = new TerrainNode(new HeightField(2, 2));

		Assert.IsType<TerrainMaterial>(terrain.Material);
		Assert.Null(terrain.SplatTexture);
		Assert.Equal(typeof(Texture2D), typeof(TerrainNode).GetProperty(nameof(TerrainNode.SplatTexture))!.PropertyType);
		Assert.NotNull(typeof(TerrainNode).GetMethod(nameof(TerrainNode.GenerateLods), Type.EmptyTypes));
	}
}
