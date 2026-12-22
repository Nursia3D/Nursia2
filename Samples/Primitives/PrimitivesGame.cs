using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Nursia;
using Nursia.Effects;
using Nursia.Graphics;
using Nursia.SceneGraph;
using Nursia.SceneGraph.Primitives;

namespace Primitives;

internal sealed class PrimitivesGame : Game
{
	private const float MoveSpeed = 4f;
	private const float LookSensitivity = 0.01f;
	private const float RollSpeed = 1.5f;
	private const int PrimitiveCount = 16;
	private const int Columns = 4;
	private const float Spacing = 3.4f;

	private readonly GraphicsDeviceManager _graphics;
	private readonly Camera _camera = new()
	{
		Position = new Vector3(0f, 6f, 14f),
		Pitch = -0.4f
	};
	private readonly List<MeshNodeBase> _nodes = [];

	private readonly string? _screenshotPath;
	private readonly int _screenshotFrame;

	private Renderer? _renderer;
	private Scene? _scene;
	private MouseState _previousMouse;
	private float _rotation;
	private int _drawFrame;

	public PrimitivesGame(
		string? screenshotPath,
		int screenshotFrame,
		DebugRenderType renderType = DebugRenderType.Normal,
		bool fxaaEnabled = true,
		bool wireframe = false,
		bool showBoundingSpheres = false)
	{
		Nrs.Game = this;
		Nrs.Debug.RenderType = renderType;
		Nrs.GraphicsSettings.FxaaEnabled = fxaaEnabled;
		Nrs.Debug.Wireframe = wireframe;
		Nrs.Debug.ShowBoundingSpheres = showBoundingSpheres;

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
		Window.Title = "Nursia - Primitives (WASD: move, QE: down/up, ZC: roll, left drag: look, Esc: exit)";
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
				FogStart = 10f,
				FogEnd = 28f,
				FogColor = new Color(24, 28, 36).ToVector3()
			}
		};

		var random = new Random();

		for (int i = 0; i < PrimitiveCount; ++i)
		{
			int kind = i < 7 ? i : random.Next(7);
			PrimitiveNodeBase node = CreatePrimitive(random, kind);

			int column = i % Columns;
			int row = i / Columns;
			var position = new Vector3(
				(column - (Columns - 1) * 0.5f) * Spacing,
				0f,
				(row - (Columns - 1) * 0.5f) * Spacing);

			AddPrimitive(_scene, node, position, random);
		}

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
		_rotation += elapsed * 0.3f;

		if (_scene is not null)
		{
			_scene.Root.LocalTransform = Matrix.CreateRotationY(_rotation);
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
				_renderer.Clear(new Color(24, 28, 36));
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
		_renderer?.Dispose();
		_renderer = null;

		foreach (MeshNodeBase node in _nodes)
		{
			node.Effect?.Dispose();
			node.Mesh.Dispose();
		}

		_nodes.Clear();
		_scene = null;

		base.UnloadContent();
	}

	private void AddPrimitive(Scene scene, PrimitiveNodeBase node, Vector3 position, Random random)
	{
		node.Effect = new BlinnPhongEffect
		{
			DiffuseColor = new Vector4(
				NextFloat(random, 0.35f, 1f),
				NextFloat(random, 0.35f, 1f),
				NextFloat(random, 0.35f, 1f),
				1f)
		};
		node.LocalTransform = Matrix.CreateRotationY(random.NextSingle() * MathHelper.TwoPi)
			* Matrix.CreateTranslation(position);

		scene.Root.AddChild(node);
		_nodes.Add(node);
	}

	private static PrimitiveNodeBase CreatePrimitive(Random random, int kind)
	{
		return kind switch
		{
			0 => new PlaneNode(NextFloat(random, 1.4f, 2.4f), NextFloat(random, 1.4f, 2.4f)),
			1 => new BoxNode(new Vector3(
				NextFloat(random, 1f, 1.8f),
				NextFloat(random, 1f, 1.8f),
				NextFloat(random, 1f, 1.8f))),
			2 => new SphereNode(NextFloat(random, 0.45f, 0.8f)),
			3 => new CylinderNode(NextFloat(random, 0.35f, 0.65f), NextFloat(random, 1f, 2f)),
			4 => new ConeNode(NextFloat(random, 0.45f, 0.8f), NextFloat(random, 1.2f, 2.2f)),
			5 => new CapsuleNode(NextFloat(random, 0.25f, 0.45f), NextFloat(random, 1.2f, 2.2f)),
			_ => new TorusNode(NextFloat(random, 0.55f, 0.85f), NextFloat(random, 0.18f, 0.32f))
		};
	}

	private static float NextFloat(Random random, float min, float max)
	{
		return min + (max - min) * random.NextSingle();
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
