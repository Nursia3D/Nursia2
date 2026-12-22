using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Myra;
using Myra.Graphics2D.UI;
using Myra.Graphics2D.UI.Styles;
using Nursia;
using Nursia.Graphics;
using Nursia.SceneGraph;
using Nursia.SceneGraph.Landscape;

namespace Terrain;

internal sealed class TerrainGame : Game
{
	private const float MoveSpeed = 300f;
	private const float LookSensitivity = 0.01f;
	private const float RollSpeed = 1.5f;
	private const int HeightFieldSize = 257;
	private const int PatchSize = 32;
	private const int DetailLevels = 4;
	private const float SkirtScale = 0.04f;
	private const int PaintTextureSize = 128;
	private const int SplatMapSize = 512;

	private static readonly Vector3 TerrainScale = new(16f, 300f, 16f);
	private static readonly Color ClearColor = new(18, 24, 34);

	private readonly GraphicsDeviceManager _graphics;
	private readonly Camera _camera = new()
	{
		Position = new Vector3(0f, 880f, 1900f),
		Pitch = -0.38f,
		NearPlane = 1f,
		FarPlane = 9000f
	};
	private readonly List<Texture2D> _textures = [];

	private readonly string? _screenshotPath;
	private readonly int _screenshotFrame;
	private readonly bool _showTerrainLods;

	private Renderer? _renderer;
	private Scene? _scene;
	private TerrainNode? _terrain;
	private Desktop? _desktop;
	private DebugOverlay? _debugOverlay;
	private MouseState _previousMouse;
	private float _fps;
	private int _drawFrame;

	public TerrainGame(
		string? screenshotPath,
		int screenshotFrame,
		CameraOptions? cameraOptions = null,
		bool showTerrainLods = false)
	{
		Nrs.Game = this;

		if (cameraOptions is CameraOptions options)
		{
			_camera.Position = options.Position;
			_camera.Yaw = MathHelper.ToRadians(options.Yaw);
			_camera.Pitch = MathHelper.ToRadians(options.Pitch);
			_camera.Roll = MathHelper.ToRadians(options.Roll);
		}

		_screenshotPath = screenshotPath;
		_screenshotFrame = screenshotFrame;
		_showTerrainLods = showTerrainLods;

		_graphics = new GraphicsDeviceManager(this)
		{
			PreferredBackBufferWidth = 1280,
			PreferredBackBufferHeight = 720,
			PreferredDepthStencilFormat = DepthFormat.Depth24,
			SynchronizeWithVerticalRetrace = true
		};

		IsMouseVisible = true;
		Window.AllowUserResizing = true;
		Window.Title = "Nursia - Terrain (WASD: move, QE: down/up, ZC: roll, left drag: look, Esc: exit)";
	}

	protected override void LoadContent()
	{
		_renderer = new Renderer();
		_scene = new Scene
		{
			Environment = new RenderEnvironment
			{
				LightDirection = new Vector3(-0.5f, -1f, -0.4f),
				LightColor = Vector3.One,
				AmbientLightColor = new Vector3(0.35f),
				FogEnabled = true,
				FogStart = 1500f,
				FogEnd = 4600f,
				FogColor = ClearColor.ToVector3()
			}
		};

		GraphicsDevice device = Nrs.GraphicsDevice;
		HeightField heightField = CreateHeightField(HeightFieldSize, HeightFieldSize, 1);
		_terrain = new TerrainNode(
			heightField,
			TerrainScale,
			patchSize: PatchSize,
			detailLevels: DetailLevels,
			skirtScale: SkirtScale);

		Texture2D grassTexture = CreatePaintTexture(
			device,
			new Color(44, 78, 34),
			new Color(74, 122, 50),
			new Color(112, 150, 68),
			1);
		Texture2D dirtTexture = CreatePaintTexture(
			device,
			new Color(82, 62, 44),
			new Color(118, 92, 64),
			new Color(152, 124, 88),
			2);
		Texture2D rockTexture = CreatePaintTexture(
			device,
			new Color(74, 78, 84),
			new Color(112, 116, 122),
			new Color(148, 152, 158),
			3);
		Texture2D snowTexture = CreatePaintTexture(
			device,
			new Color(178, 194, 212),
			new Color(222, 228, 236),
			new Color(248, 250, 254),
			5);
		Texture2D splatTexture = CreateSplatMap(device, heightField, TerrainScale, 4);

		_textures.Add(grassTexture);
		_textures.Add(dirtTexture);
		_textures.Add(rockTexture);
		_textures.Add(snowTexture);
		_textures.Add(splatTexture);

		_terrain.SplatTexture = splatTexture;
		_terrain.Layers.Add(new TerrainLayer
		{
			Texture = grassTexture,
			Repeat = new Vector2(48f),
			BlendMask = new Vector4(1f, 0f, 0f, 0f),
			Tint = new Vector4(0.9f, 1f, 0.85f, 1f)
		});
		_terrain.Layers.Add(new TerrainLayer
		{
			Texture = dirtTexture,
			Repeat = new Vector2(40f),
			BlendMask = new Vector4(0f, 1f, 0f, 0f),
			Tint = new Vector4(1f, 0.95f, 0.88f, 1f)
		});
		_terrain.Layers.Add(new TerrainLayer
		{
			Texture = rockTexture,
			Repeat = new Vector2(32f),
			BlendMask = new Vector4(0f, 0f, 1f, 0f),
			Tint = new Vector4(0.92f, 0.95f, 1f, 1f)
		});
		_terrain.Layers.Add(new TerrainLayer
		{
			Texture = snowTexture,
			Repeat = new Vector2(24f),
			BlendMask = new Vector4(0f, 0f, 0f, 1f),
			Tint = new Vector4(0.95f, 0.98f, 1f, 1f)
		});

		_scene.Root.AddChild(_terrain);

		MyraEnvironment.Game = this;
		Stylesheet.Current = DefaultAssets.DefaultStylesheet;
		_debugOverlay = new DebugOverlay
		{
			ShowTerrainLods = _showTerrainLods
		};
		_desktop = new Desktop { Root = _debugOverlay };

		_previousMouse = Mouse.GetState();
		_camera.AspectRatio = GraphicsDevice.Viewport.AspectRatio;
	}

	protected override void Update(GameTime gameTime)
	{
		KeyboardState keyboard = Keyboard.GetState();

		if (keyboard.IsKeyDown(Keys.Escape))
		{
			Exit();
		}

		float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
		if (elapsed > 0f)
		{
			float instantaneousFps = 1f / elapsed;
			_fps = _fps <= 0f
				? instantaneousFps
				: _fps + (instantaneousFps - _fps) * 0.1f;
		}

		UpdateCameraMovement(keyboard, elapsed);
		UpdateMouseCamera();

		base.Update(gameTime);
	}

	protected override void Draw(GameTime gameTime)
	{
		if (_renderer is not null && _scene is not null)
		{
			_camera.AspectRatio = GraphicsDevice.Viewport.AspectRatio;

			_renderer.Begin(_camera, _scene.Environment);
			try
			{
				_renderer.Clear(ClearColor);
				_scene.Render(_renderer);
			}
			finally
			{
				_renderer.End();
			}
		}

		base.Draw(gameTime);

		_debugOverlay?.Update(
			_camera,
			_renderer?.Statistics,
			_fps,
			gameTime.TotalGameTime.TotalMilliseconds);
		_desktop?.Render();

		if (_screenshotPath is not null && ++_drawFrame >= _screenshotFrame)
		{
			ScreenshotWriter.Save(GraphicsDevice, _screenshotPath);
			Exit();
		}
	}

	protected override void UnloadContent()
	{
		_terrain?.Dispose();
		_terrain = null;

		foreach (Texture2D texture in _textures)
		{
			texture.Dispose();
		}

		_textures.Clear();

		_renderer?.Dispose();
		_renderer = null;
		_scene = null;
		_desktop = null;
		_debugOverlay = null;

		base.UnloadContent();
	}

	private static HeightField CreateHeightField(int columns, int rows, int seed)
	{
		var heightField = new HeightField(columns, rows);

		for (int row = 0; row < rows; ++row)
		{
			for (int column = 0; column < columns; ++column)
			{
				float u = (float)column / (columns - 1);
				float v = (float)row / (rows - 1);
				float baseHeight = Fbm(u * 3.5f, v * 3.5f, 5, seed);
				float ridge = Fbm(u * 6f + 2.3f, v * 6f + 1.7f, 4, seed + 23);
				ridge = 1f - MathF.Abs(ridge * 2f - 1f);
				float height = baseHeight * 0.72f + ridge * ridge * 0.36f;
				heightField[column, row] = Math.Clamp(height, 0f, 1f);
			}
		}

		return heightField;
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
				float coarse = TileFbm(u, v, 4, seed);
				float detail = TileFbm(u + 0.37f, v + 0.61f, 4, seed + 17);
				float fine = TileNoise(u * 64f, v * 64f, 64, seed + 43);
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

	private static Texture2D CreateSplatMap(
		GraphicsDevice device,
		HeightField heightField,
		Vector3 scale,
		int seed)
	{
		var pixels = new Color[SplatMapSize * SplatMapSize];
		int columns = heightField.Columns;
		int rows = heightField.Rows;

		for (int y = 0; y < SplatMapSize; ++y)
		{
			float v = (float)y / (SplatMapSize - 1);
			float gridZ = (1f - v) * (rows - 1);

			for (int x = 0; x < SplatMapSize; ++x)
			{
				float u = (float)x / (SplatMapSize - 1);
				float gridX = u * (columns - 1);
				float height = heightField.GetHeight(gridX, gridZ);
				float heightLeft = heightField.GetHeight(gridX - 0.5f, gridZ);
				float heightRight = heightField.GetHeight(gridX + 0.5f, gridZ);
				float heightDown = heightField.GetHeight(gridX, gridZ - 0.5f);
				float heightUp = heightField.GetHeight(gridX, gridZ + 0.5f);
				float slopeX = (heightRight - heightLeft) * scale.Y / scale.X;
				float slopeZ = (heightUp - heightDown) * scale.Y / scale.Z;
				float slope = MathF.Sqrt(slopeX * slopeX + slopeZ * slopeZ);
				float noise = Fbm(u * 9f, v * 9f, 4, seed + 101) - 0.5f;
				float heightVariation = Math.Clamp(height + noise * 0.08f, 0f, 1f);
				float slopeVariation = MathF.Max(0f, slope + noise * 0.25f);

				float snow = SmoothStep(0.66f, 0.82f, heightVariation)
					* (1f - 0.8f * SmoothStep(0.35f, 0.95f, slopeVariation));
				float rock = (SmoothStep(0.22f, 0.65f, slopeVariation)
					+ 0.35f * SmoothStep(0.5f, 0.78f, heightVariation)
					+ 0.12f * MathF.Max(0f, noise))
					* (1f - 0.85f * snow);
				float dirt = SmoothStep(0.22f, 0.46f, heightVariation)
					* (1f - SmoothStep(0.45f, 0.8f, slopeVariation))
					* (1f - snow);
				float grass = (1f - SmoothStep(0.4f, 0.68f, heightVariation))
					* (1f - 0.75f * SmoothStep(0.22f, 0.6f, slopeVariation))
					* (1f - snow)
					+ 0.03f;

				grass = MathF.Max(0f, grass);
				dirt = MathF.Max(0f, dirt);
				rock = MathF.Max(0f, rock);
				snow = MathF.Max(0f, snow);

				float sum = grass + dirt + rock + snow;
				if (sum <= 0.0001f)
				{
					grass = 1f;
					sum = 1f;
				}

				pixels[x + y * SplatMapSize] = new Color(
					(byte)(grass / sum * 255f),
					(byte)(dirt / sum * 255f),
					(byte)(rock / sum * 255f),
					(byte)(snow / sum * 255f));
			}
		}

		var texture = new Texture2D(device, SplatMapSize, SplatMapSize);
		texture.SetData(pixels);
		return texture;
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

	private static float TileFbm(float u, float v, int octaves, int seed)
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

	private static float TileNoise(float x, float y, int period, int seed)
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

	private static int Wrap(int value, int period)
	{
		int result = value % period;
		return result < 0 ? result + period : result;
	}

	private static float Hash(int x, int y, int seed)
	{
		uint hash = unchecked((uint)(x * 374761393 + y * 668265263 + seed * 1442695041));
		hash = unchecked((hash ^ (hash >> 13)) * 1274126177u);
		hash ^= hash >> 16;
		return (hash & 0xffffu) / 65535f;
	}

	private static float SmoothStep(float edge0, float edge1, float x)
	{
		float t = Math.Clamp((x - edge0) / (edge1 - edge0), 0f, 1f);
		return t * t * (3f - 2f * t);
	}

	private void UpdateCameraMovement(KeyboardState keyboard, float elapsed)
	{
		Vector3 move = Vector3.Zero;

		if (keyboard.IsKeyDown(Keys.W))
		{
			move += _camera.Forward;
		}

		if (keyboard.IsKeyDown(Keys.S))
		{
			move -= _camera.Forward;
		}

		if (keyboard.IsKeyDown(Keys.D))
		{
			move += _camera.Right;
		}

		if (keyboard.IsKeyDown(Keys.A))
		{
			move -= _camera.Right;
		}

		if (keyboard.IsKeyDown(Keys.E))
		{
			move += Vector3.Up;
		}

		if (keyboard.IsKeyDown(Keys.Q))
		{
			move -= Vector3.Up;
		}

		if (keyboard.IsKeyDown(Keys.Z))
		{
			_camera.Roll += RollSpeed * elapsed;
		}

		if (keyboard.IsKeyDown(Keys.C))
		{
			_camera.Roll -= RollSpeed * elapsed;
		}

		if (move != Vector3.Zero)
		{
			_camera.Position += Vector3.Normalize(move) * MoveSpeed * elapsed;
		}
	}

	private void UpdateMouseCamera()
	{
		MouseState mouse = Mouse.GetState();

		int deltaX = mouse.X - _previousMouse.X;
		int deltaY = mouse.Y - _previousMouse.Y;

		if (mouse.LeftButton == ButtonState.Pressed)
		{
			_camera.Yaw -= deltaX * LookSensitivity;
			_camera.Pitch -= deltaY * LookSensitivity;
		}

		_previousMouse = mouse;
	}
}
