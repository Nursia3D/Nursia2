using System.Collections.Generic;
using AssetManagementBase;
using DigitalRiseModel;
using DigitalRiseModel.Animation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Nursia;
using Nursia.Effects;
using Nursia.Graphics;
using Nursia.SceneGraph;
using Nursia.SceneGraph.Primitives;

namespace Character;

internal sealed class CharacterGame : Game
{
	private const float MoveSpeed = 4f;
	private const float LookSensitivity = 0.01f;
	private const float RollSpeed = 1.5f;

	private readonly GraphicsDeviceManager _graphics;
	private readonly Camera _camera = new()
	{
		Position = new Vector3(0f, 1.4f, 4f),
		Pitch = -0.08f
	};
	private readonly string? _screenshotPath;
	private readonly int _screenshotFrame;

	private Renderer? _renderer;
	private Scene? _scene;
	private AssetManager? _assetManager;
	private DrModel? _model;
	private DrModelInstance? _instance;
	private AnimationController? _animation;
	private ModelNode? _modelNode;
	private PlaneNode? _ground;
	private MouseState _previousMouse;
	private int _drawFrame;

	public CharacterGame(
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
		Window.Title = "Nursia - Character (WASD: move, QE: down/up, ZC: roll, left drag: look, Esc: exit)";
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
				AmbientLightColor = new Vector3(0.35f)
			}
		};

		string assetsDirectory = Path.Combine(AppContext.BaseDirectory, "Assets");
		_assetManager = AssetManager.CreateFileAssetManager(assetsDirectory);
		_model = _assetManager.LoadDrModel(Nrs.GraphicsDevice, "mixamo.gltf");
		_instance = new DrModelInstance(_model);
		_animation = new AnimationController(_instance);
		_animation.Play("Idle", AnimationFlags.Loop);

		_modelNode = new ModelNode(_instance)
		{
			Effect = new BlinnPhongEffect(skinned: true)
			{
				DiffuseColor = new Vector4(0.32f, 0.66f, 0.78f, 1f),
				SpecularColor = new Vector4(0.2f, 0.2f, 0.2f, 1f),
				SpecularPower = 24f
			}
		};
		_scene.Root.AddChild(_modelNode);

		_ground = new PlaneNode(12f, 12f)
		{
			Effect = new BlinnPhongEffect
			{
				DiffuseColor = new Vector4(0.22f, 0.28f, 0.24f, 1f),
				SpecularColor = new Vector4(0.02f, 0.02f, 0.02f, 1f)
			}
		};
		_scene.Root.AddChild(_ground);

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
		_animation?.Update(gameTime.ElapsedGameTime);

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

		if (_ground is not null)
		{
			_ground.Effect?.Dispose();
			_ground.Mesh.Dispose();
			_ground = null;
		}

		if (_modelNode is not null)
		{
			_modelNode.Effect?.Dispose();
			_modelNode = null;
		}

		if (_model is not null)
		{
			foreach (DrModelMesh mesh in _model.Meshes)
			{
				mesh.Dispose();
			}

			_model = null;
		}

		_assetManager?.Unload();
		_assetManager = null;
		_instance = null;
		_animation = null;
		_scene = null;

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
