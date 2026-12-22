using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
		Assert.Throws<ArgumentOutOfRangeException>(() => new TerrainNode(heightField, Vector3.One, 1, 1, -1f));
	}

	[Fact]
	public void TerrainNode_CreatesPatchGrid()
	{
		var heightField = new HeightField(5, 5);
		var terrain = new TerrainNode(heightField, Vector3.One, patchSize: 2);

		Assert.Equal(SceneNodeFlags.Renderable, terrain.Flags);
		Assert.Equal(4, terrain.Patches.Count);
		Assert.Equal(0, terrain.Patches[0].Row);
		Assert.Equal(0, terrain.Patches[0].Column);
		Assert.Equal(1, terrain.Patches[3].Row);
		Assert.Equal(1, terrain.Patches[3].Column);
	}

	[Fact]
	public void TerrainNode_CreatesDetailLevels()
	{
		var heightField = new HeightField(5, 5);
		var terrain = new TerrainNode(heightField, Vector3.One, patchSize: 4, detailLevels: 3);

		Assert.Single(terrain.Patches);
		Assert.Equal(3, terrain.Patches[0].LevelCount);
	}

	[Fact]
	public void TerrainNode_WithSkirt_BuildsPatches()
	{
		var heightField = new HeightField(3, 3);
		var terrain = new TerrainNode(heightField, Vector3.One, patchSize: 2, skirtScale: 0.1f);

		Assert.Single(terrain.Patches);
		Assert.Equal(1, terrain.Patches[0].LevelCount);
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
	public void TerrainNode_HasSplatTexture()
	{
		var terrain = new TerrainNode(new HeightField(2, 2));

		Assert.Null(terrain.SplatTexture);
		Assert.Equal(typeof(Texture2D), typeof(TerrainNode).GetProperty(nameof(TerrainNode.SplatTexture))!.PropertyType);
	}
}
