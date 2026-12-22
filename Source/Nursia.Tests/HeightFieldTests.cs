using Nursia.SceneGraph.Landscape;
using Xunit;

namespace Nursia.Tests;

public sealed class HeightFieldTests
{
	[Fact]
	public void Constructor_ValidatesDimensions()
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => new HeightField(1, 2));
		Assert.Throws<ArgumentOutOfRangeException>(() => new HeightField(2, 1));
	}

	[Fact]
	public void Constructor_FromArray_CopiesValues()
	{
		var heights = new[] { 1f, 2f, 3f, 4f };
		var heightField = new HeightField(heights, 2, 2);
		heights[0] = 10f;

		Assert.Equal(1f, heightField[0, 0]);
		Assert.Equal(2f, heightField[1, 0]);
		Assert.Equal(3f, heightField[0, 1]);
		Assert.Equal(4f, heightField[1, 1]);
	}

	[Fact]
	public void Constructor_FromArray_WithWrongLength_Throws()
	{
		Assert.Throws<ArgumentException>(() => new HeightField(new[] { 1f, 2f, 3f }, 2, 2));
	}

	[Fact]
	public void Indexer_GetsAndSetsHeights()
	{
		var heightField = new HeightField(3, 4);
		heightField[2, 3] = 7.5f;

		Assert.Equal(3, heightField.Columns);
		Assert.Equal(4, heightField.Rows);
		Assert.Equal(7.5f, heightField[2, 3]);
	}

	[Fact]
	public void GetHeight_InterpolatesBilinearly()
	{
		var heightField = new HeightField(2, 2);
		heightField[0, 0] = 0f;
		heightField[1, 0] = 1f;
		heightField[0, 1] = 2f;
		heightField[1, 1] = 3f;

		Assert.Equal(1.5f, heightField.GetHeight(0.5f, 0.5f), 4);
		Assert.Equal(1.25f, heightField.GetHeight(0.25f, 0.5f), 4);
		Assert.Equal(0.75f, heightField.GetHeight(0.25f, 0.25f), 4);
	}

	[Fact]
	public void GetHeight_ClampsToBounds()
	{
		var heightField = new HeightField(2, 2);
		heightField[0, 0] = 1f;
		heightField[1, 0] = 2f;
		heightField[0, 1] = 3f;
		heightField[1, 1] = 4f;

		Assert.Equal(1f, heightField.GetHeight(-10f, -10f));
		Assert.Equal(4f, heightField.GetHeight(10f, 10f));
	}
}
