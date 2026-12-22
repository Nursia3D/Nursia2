using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.SceneGraph.Landscape;

namespace RacingGame;

internal static class TerrainFactory
{
	private const int PaintTextureSize = 128;
	private const int SplatMapSize = 512;
	private const int PatchSize = 32;
	private const int DetailLevels = 3;
	private const float SkirtScale = 0.05f;

	public static TerrainNode Create(GraphicsDevice device, Track track, ICollection<Texture2D> textures)
	{
		ArgumentNullException.ThrowIfNull(device);
		ArgumentNullException.ThrowIfNull(track);
		ArgumentNullException.ThrowIfNull(textures);

		HeightField heightField = track.CreateHeightField();
		var terrain = new TerrainNode(
			heightField,
			new Vector3(Track.CellSize, Track.TerrainHeightScale, Track.CellSize),
			patchSize: PatchSize,
			detailLevels: DetailLevels,
			skirtScale: SkirtScale);

		Texture2D grassTexture = CreatePaintTexture(
			device,
			new Color(39, 71, 32),
			new Color(70, 112, 47),
			new Color(106, 142, 63),
			3);
		Texture2D rockTexture = CreatePaintTexture(
			device,
			new Color(68, 71, 75),
			new Color(104, 106, 110),
			new Color(141, 140, 135),
			7);
		Texture2D sandTexture = CreatePaintTexture(
			device,
			new Color(154, 136, 98),
			new Color(194, 175, 128),
			new Color(224, 209, 165),
			11);
		Texture2D roadTexture = CreatePaintTexture(
			device,
			new Color(29, 31, 35),
			new Color(46, 48, 53),
			new Color(68, 70, 75),
			17);

		Color[] splatColors = track.BuildSplatMap(heightField, SplatMapSize);
		var splatTexture = new Texture2D(device, SplatMapSize, SplatMapSize);
		splatTexture.SetData(splatColors);

		textures.Add(grassTexture);
		textures.Add(rockTexture);
		textures.Add(sandTexture);
		textures.Add(roadTexture);
		textures.Add(splatTexture);

		terrain.SplatTexture = splatTexture;
		terrain.Layers.Add(new TerrainLayer
		{
			Texture = grassTexture,
			Repeat = new Vector2(96f),
			BlendMask = new Vector4(1f, 0f, 0f, 0f),
			Tint = new Vector4(0.95f, 1f, 0.9f, 1f)
		});
		terrain.Layers.Add(new TerrainLayer
		{
			Texture = rockTexture,
			Repeat = new Vector2(64f),
			BlendMask = new Vector4(0f, 1f, 0f, 0f),
			Tint = new Vector4(0.95f, 0.97f, 1f, 1f)
		});
		terrain.Layers.Add(new TerrainLayer
		{
			Texture = sandTexture,
			Repeat = new Vector2(80f),
			BlendMask = new Vector4(0f, 0f, 1f, 0f),
			Tint = new Vector4(1f, 0.97f, 0.9f, 1f)
		});
		terrain.Layers.Add(new TerrainLayer
		{
			Texture = roadTexture,
			Repeat = new Vector2(104f),
			BlendMask = new Vector4(0f, 0f, 0f, 1f),
			Tint = new Vector4(1f, 1f, 1f, 1f)
		});
		terrain.GenerateLods();

		return terrain;
	}

	private static Texture2D CreatePaintTexture(
		GraphicsDevice device,
		Color darkColor,
		Color baseColor,
		Color lightColor,
		int seed)
	{
		var pixels = new Color[PaintTextureSize * PaintTextureSize];

		for (int y = 0; y < PaintTextureSize; ++y)
		{
			float v = (float)y / PaintTextureSize;
			for (int x = 0; x < PaintTextureSize; ++x)
			{
				float u = (float)x / PaintTextureSize;
				float coarse = Noise.TileFbm(u, v, 4, seed);
				float detail = Noise.TileFbm(u + 0.37f, v + 0.61f, 4, seed + 17);
				float fine = Noise.TileNoise(u * 64f, v * 64f, 64, seed + 43);
				float value = Math.Clamp(coarse * 0.62f + detail * 0.28f + fine * 0.10f, 0f, 1f);
				Color color = value < 0.5f
					? Color.Lerp(darkColor, baseColor, value * 2f)
					: Color.Lerp(baseColor, lightColor, (value - 0.5f) * 2f);
				float grain = 0.92f + fine * 0.16f;
				pixels[x + y * PaintTextureSize] = new Color(
					(byte)Math.Clamp(color.R * grain, 0f, 255f),
					(byte)Math.Clamp(color.G * grain, 0f, 255f),
					(byte)Math.Clamp(color.B * grain, 0f, 255f));
			}
		}

		var texture = new Texture2D(device, PaintTextureSize, PaintTextureSize);
		texture.SetData(pixels);
		return texture;
	}
}
