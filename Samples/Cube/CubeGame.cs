using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Nursia;
using Nursia.Graphics;

namespace Cube;

internal sealed class CubeGame : Game
{
	private const float MoveSpeed = 4f;
	private const float LookSensitivity = 0.01f;
	private const float RollSpeed = 1.5f;

	private readonly GraphicsDeviceManager _graphics;
	private readonly Camera _camera = new()
	{
		Position = new Vector3(0f, 2f, 6f),
		Pitch = -0.3f
	};

	private readonly string? _screenshotPath;
	private readonly int _screenshotFrame;

	private Renderer? _renderer;
	private DrModel? _model;
	private DrModelInstance? _instance;
	private MouseState _previousMouse;
	private float _rotation;
	private int _drawFrame;

	public CubeGame(string? screenshotPath, int screenshotFrame)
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
		Window.Title = "Nursia - Cube (WASD: move, QE: down/up, ZC: roll, left drag: look, Esc: exit)";
	}

	protected override void LoadContent()
	{
		_renderer = new Renderer();

		var part = MeshPrimitives.CreateBox(GraphicsDevice, new Vector3(2f));
		part.Material = new DrMaterial
		{
			Name = "Cube",
			BaseColorFactor = new Color(230, 140, 60).ToVector4(),
			MetallicFactor = 0f,
			RoughnessFactor = 0.65f
		};

		var root = new DrModelBone("Root")
		{
			Mesh = new DrModelMesh([part]) { Name = "CubeMesh" }
		};

		_model = new DrModel(root);
		_instance = new DrModelInstance(_model);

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
		_rotation += elapsed * 0.8f;

		UpdateCameraMovement(keyboard, elapsed);
		UpdateMouseCamera();

		base.Update(gameTime);
	}

	protected override void Draw(GameTime gameTime)
	{
		if (_renderer is not null && _instance is not null)
		{
			_camera.AspectRatio = GraphicsDevice.Viewport.AspectRatio;

			_renderer.Begin(_camera);
			try
			{
				_renderer.Clear(new Color(24, 28, 36));
				Matrix world = Matrix.CreateRotationY(_rotation) * Matrix.CreateRotationX(_rotation * 0.5f);
				_renderer.Draw(_instance, world);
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
		_renderer?.Dispose();
		_renderer = null;

		if (_model is not null)
		{
			foreach (DrModelMesh mesh in _model.Meshes)
			{
				mesh.Dispose();
			}
		}

		_model = null;
		_instance = null;

		base.UnloadContent();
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
