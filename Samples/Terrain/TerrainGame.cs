using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Nursia;
using Nursia.Graphics;
using Nursia.SceneGraph;
using Nursia.SceneGraph.Landscape;

namespace Terrain;

internal sealed class TerrainGame : Game
{
	private const float MoveSpeed = 18f;
	private const float LookSensitivity = 0.01f;
	private const float RollSpeed = 1.5f;
	private const int HeightFieldSize = 65;
	private const int PatchSize = 16;
	private const int DetailLevels = 3;
	private const float SkirtScale = 0.05f;

	private static readonly Color ClearColor = new(18, 24, 34);

	private readonly GraphicsDeviceManager _graphics;
	private readonly Camera _camera = new()
	{
		Position = new Vector3(0f, 55f, 120f),
		Pitch = -0.38f,
		FarPlane = 600f
	};
	private readonly List<Texture2D> _textures = [];

	private readonly string? _screenshotPath;
	private readonly int _screenshotFrame;

	private Renderer? _renderer;
	private Scene? _scene;
	private TerrainNode? _terrain;
	private MouseState _previousMouse;
	private int _drawFrame;

	public TerrainGame(string? screenshotPath, int screenshotFrame)
	{
		Nrs.Game = this;

		_screenshotPath = screenshotPath;
		_screenshotFrame = screenshotFrame;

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
				FogStart = 100f,
				FogEnd = 280f,
				FogColor = ClearColor.ToVector3()
			}
		};

		GraphicsDevice device = Nrs.GraphicsDevice;
		HeightField heightField = CreateHeightField(HeightFieldSize, HeightFieldSize);
		_terrain = new TerrainNode(
			heightField,
			new Vector3(4f, 18f, 4f),
			patchSize: PatchSize,
			detailLevels: DetailLevels,
			skirtScale: SkirtScale);

		Texture2D grassTexture = CreateGroundTexture(device, new Color(72, 122, 48), 1);
		Texture2D dirtTexture = CreateGroundTexture(device, new Color(124, 92, 60), 2);
		Texture2D rockTexture = CreateGroundTexture(device, new Color(112, 118, 126), 3);
		Texture2D dirtBlend = CreateBlendMap(device, 4);
		Texture2D rockBlend = CreateBlendMap(device, 7);

		_textures.Add(grassTexture);
		_textures.Add(dirtTexture);
		_textures.Add(rockTexture);
		_textures.Add(dirtBlend);
		_textures.Add(rockBlend);

		_terrain.Layers.Add(new TerrainLayer
		{
			Texture = grassTexture,
			Repeat = new Vector2(10f)
		});
		_terrain.Layers.Add(new TerrainLayer
		{
			Texture = dirtTexture,
			Repeat = new Vector2(8f),
			BlendTexture = dirtBlend,
			BlendChannel = 0
		});
		_terrain.Layers.Add(new TerrainLayer
		{
			Texture = rockTexture,
			Repeat = new Vector2(6f),
			BlendTexture = rockBlend,
			BlendChannel = 1
		});

		_scene.Root.AddChild(_terrain);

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

		base.UnloadContent();
	}

	private static HeightField CreateHeightField(int columns, int rows)
	{
		var heightField = new HeightField(columns, rows);
		float centerX = (columns - 1) * 0.5f;
		float centerZ = (rows - 1) * 0.5f;

		for (int row = 0; row < rows; ++row)
		{
			for (int column = 0; column < columns; ++column)
			{
				float x = (column - centerX) / centerX;
				float z = (row - centerZ) / centerZ;
				float height = 0.38f
					+ 0.24f * MathF.Sin(x * 5.1f + MathF.Cos(z * 3.3f)) * MathF.Cos(z * 4.2f)
					+ 0.12f * MathF.Sin(x * 11f) * MathF.Cos(z * 9f + 1.3f)
					+ 0.06f * MathF.Sin((x + z) * 17f);
				heightField[column, row] = Math.Clamp(height, 0.05f, 0.95f);
			}
		}

		return heightField;
	}

	private static Texture2D CreateGroundTexture(GraphicsDevice device, Color baseColor, int seed)
	{
		const int size = 64;
		var random = new Random(seed);
		var pixels = new Color[size * size];

		for (int y = 0; y < size; ++y)
		{
			for (int x = 0; x < size; ++x)
			{
				float noise = (float)(random.NextDouble() - 0.5) * 2f;
				float pattern = MathF.Sin(x * 0.35f) * MathF.Cos(y * 0.31f);
				float factor = 1f + noise * 0.16f + pattern * 0.06f;
				pixels[x + y * size] = new Color(
					(byte)Math.Clamp(baseColor.R * factor, 0f, 255f),
					(byte)Math.Clamp(baseColor.G * factor, 0f, 255f),
					(byte)Math.Clamp(baseColor.B * factor, 0f, 255f));
			}
		}

		var texture = new Texture2D(device, size, size);
		texture.SetData(pixels);
		return texture;
	}

	private static Texture2D CreateBlendMap(GraphicsDevice device, int seed)
	{
		const int size = 64;
		var pixels = new Color[size * size];

		for (int y = 0; y < size; ++y)
		{
			for (int x = 0; x < size; ++x)
			{
				byte red = EvaluateBlend(x, y, seed, 0.22f);
				byte green = EvaluateBlend(x, y, seed + 17, 0.31f);
				byte blue = EvaluateBlend(x, y, seed + 31, 0.14f);
				pixels[x + y * size] = new Color(red, green, blue);
			}
		}

		var texture = new Texture2D(device, size, size);
		texture.SetData(pixels);
		return texture;
	}

	private static byte EvaluateBlend(int x, int y, int seed, float frequency)
	{
		float value = 0.5f
			+ 0.35f * MathF.Sin(x * frequency + seed * 0.7f) * MathF.Cos(y * frequency + 0.3f)
			+ 0.10f * MathF.Sin((x + y) * frequency * 2.1f + seed);
		return (byte)(Math.Clamp(value, 0f, 1f) * 255f);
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
