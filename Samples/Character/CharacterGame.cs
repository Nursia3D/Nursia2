using System.Diagnostics;
using AssetManagementBase;
using Character.UI;
using DigitalRiseModel;
using DigitalRiseModel.Animation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Myra;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;
using Myra.Graphics2D.UI.Styles;
using Nursia;
using Nursia.Graphics;
using Nursia.SceneGraph;

namespace Character;

/// <summary>
/// Character movement sample. WASD drives the character across a flat field, the mouse turns
/// the character, and the camera follows behind its back. Movement switches between the
/// <c>Idle</c> and <c>Run</c> clips, R draws or sheathes the sword, switching to the
/// greatsword idle and run clips while it is held, and a left click slashes with the drawn
/// sword.
/// </summary>
internal sealed class CharacterGame : Game
{
	private const float TurnPerPixel = 0.005f;
	private const float FieldSize = 40f;

	private readonly GraphicsDeviceManager _graphics;
	private readonly CommandLineOptions _options;
	private readonly CharacterCamera _camera;

	private AssetManager? _assetManager;
	private Scene? _scene;
	private DrModel? _characterModel;
	private DrModel? _swordModel;
	private DrModelInstance? _characterInstance;
	private DrModelMesh? _fieldMesh;
	private ModelNode? _fieldNode;
	private ModelNode? _characterNode;
	private ModelNode? _swordNode;
	private CharacterController? _controller;
	private Renderer? _renderer;
	private Desktop? _desktop;
	private MouseState _previousMouse;
	private StatsPanel? _statsPanel;
	private TreePanel? _treePanel;
	private ControlsPanel? _controlsPanel;
	private long _lastFrameTimestamp;
	private double _smoothedFrameTimeMs;
	private bool _mouseLocked = true;
	private bool _escapeWasDown;
	private bool _slashWasDown;
	private int _drawFrame;

	public CharacterGame(CommandLineOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);

		_options = options;
		_camera = new CharacterCamera(options);

		Nrs.Game = this;
		Nrs.Debug.RenderType = options.RenderType;
		Nrs.GraphicsSettings.FxaaEnabled = options.FxaaEnabled;
		Nrs.Debug.Wireframe = options.Wireframe;
		Nrs.Debug.ShowBoundingSpheres = options.ShowBoundingSpheres;

		MyraEnvironment.Game = this;

		_graphics = new GraphicsDeviceManager(this)
		{
			PreferredBackBufferWidth = 1280,
			PreferredBackBufferHeight = 720,
			PreferredDepthStencilFormat = DepthFormat.Depth24,
			SynchronizeWithVerticalRetrace = options.ScreenshotPath is null
		};

		IsMouseVisible = false;
		Window.AllowUserResizing = true;
		Window.Title = "Character - WASD: move, Left click: slash, R: draw/sheath sword, mouse: turn, Escape: toggle mouse lock";
	}

	protected override void LoadContent()
	{
		string assetsDirectory = Path.Combine(AppContext.BaseDirectory, "Assets");
		_assetManager = AssetManager.CreateFileAssetManager(assetsDirectory);
		_characterModel = _assetManager.LoadDrModel(Nrs.GraphicsDevice, "mixamo.gltf");
		_swordModel = _assetManager.LoadDrModel(Nrs.GraphicsDevice, "sword.gltf");
		_characterInstance = new DrModelInstance(_characterModel);

		_scene = new Scene
		{
			Environment = new RenderEnvironment
			{
				SkyEnabled = false,
				LightDirection = new Vector3(-0.5f, -1f, -0.4f),
				LightColor = Vector3.One,
				AmbientLightColor = new Vector3(0.35f)
			}
		};

		// The field is a wireframe grid so the ground reads as an outline without hiding the
		// character behind a solid plane.
		DrModelMeshPart field = MeshPrimitives.CreatePlaneLines(
			Nrs.GraphicsDevice,
			FieldSize,
			FieldSize,
			segmentsX: 40,
			segmentsZ: 40);
		field.Material = new DrMaterial
		{
			Name = "Field",
			BaseColorFactor = new Vector4(0.35f, 0.55f, 0.35f, 1f),
			Unlit = true
		};
		_fieldMesh = new DrModelMesh([field]);
		var fieldModel = new DrModel(new DrModelBone("Field", _fieldMesh));
		_fieldNode = new ModelNode(new DrModelInstance(fieldModel));
		_scene.Root.AddChild(_fieldNode);

		_characterNode = new ModelNode(_characterInstance);
		_scene.Root.AddChild(_characterNode);

		_swordNode = new ModelNode(new DrModelInstance(_swordModel));
		_controller = new CharacterController(
			_characterModel,
			_characterInstance,
			_characterNode,
			_swordNode);
		if (_options.Yaw is float yaw)
		{
			_controller.Turn(yaw);
		}

		_renderer = new Renderer();

		Stylesheet.Current = DefaultAssets.DefaultStylesheet;
		CreateUI();
		_controller.PlayLocomotion(moving: false);

		// Start locked so the mouse drives the camera immediately.
		Mouse.SetPosition(
			GraphicsDevice.Viewport.Width / 2,
			GraphicsDevice.Viewport.Height / 2);
		_controlsPanel?.SetMouseLocked(_mouseLocked);
		_previousMouse = Mouse.GetState();
	}

	protected override void Update(GameTime gameTime)
	{
		if (_scene is null || _controller is null)
		{
			return;
		}

		KeyboardState keyboard = Keyboard.GetState();
		MouseState mouse = Mouse.GetState();

		if (keyboard.IsKeyDown(Keys.Escape))
		{
			if (!_escapeWasDown)
			{
				ToggleMouseLock();
			}

			_escapeWasDown = true;
		}
		else
		{
			_escapeWasDown = false;
		}

		float deltaSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;

		if (!IsMouseOverGui() && _mouseLocked)
		{
			TurnFromMouse();
		}

		Vector2 moveInput = GetMoveInput(keyboard);
		bool slashPressed = mouse.LeftButton == ButtonState.Pressed && !_slashWasDown;
		_slashWasDown = mouse.LeftButton == ButtonState.Pressed;
		if (IsMouseOverGui())
		{
			slashPressed = false;
		}

		_controller.Update(
			deltaSeconds,
			gameTime.ElapsedGameTime,
			moveInput,
			keyboard.IsKeyDown(Keys.R),
			slashPressed,
			keyboard.IsKeyDown(Keys.Space));

		_camera.Follow(_controller.Height, deltaSeconds);
		UpdateTreePanel();

		base.Update(gameTime);
	}

	protected override void Draw(GameTime gameTime)
	{
		if (_scene is not null && _renderer is not null && _controller is not null)
		{
			_camera.Update(
				_controller.Position,
				_controller.Forward,
				GraphicsDevice.Viewport.AspectRatio);

			_renderer.Begin(_camera.Camera, _scene.Environment);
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

		UpdateStats();
		_desktop?.Render();

		base.Draw(gameTime);

		++_drawFrame;

		if (_options.ScreenshotPath is { } screenshotPath
			&& _drawFrame == _options.ScreenshotFrame)
		{
			ScreenshotWriter.Save(GraphicsDevice, screenshotPath);
			Exit();
		}
	}

	protected override void UnloadContent()
	{
		_desktop?.Dispose();
		_desktop = null;

		_renderer?.Dispose();
		_renderer = null;

		_fieldNode?.Dispose();
		_characterNode?.Dispose();
		_swordNode?.Dispose();
		_fieldNode = null;
		_characterNode = null;
		_swordNode = null;

		_fieldMesh?.Dispose();
		_fieldMesh = null;

		if (_characterModel is not null)
		{
			foreach (DrModelMesh mesh in _characterModel.Meshes)
			{
				mesh.Dispose();
			}
		}

		if (_swordModel is not null)
		{
			foreach (DrModelMesh mesh in _swordModel.Meshes)
			{
				mesh.Dispose();
			}
		}

		_characterModel = null;
		_swordModel = null;
		_characterInstance = null;
		_controller = null;
		_scene = null;

		_assetManager?.Unload();

		base.UnloadContent();
	}

	private void CreateUI()
	{
		_desktop = new Desktop();

		var root = new Panel();
		_controlsPanel = new ControlsPanel
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(8)
		};

		root.Widgets.Add(_controlsPanel);

		_statsPanel = new StatsPanel
		{
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(8)
		};
		root.Widgets.Add(_statsPanel);

		_treePanel = new TreePanel
		{
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Bottom,
			Margin = new Thickness(8)
		};
		root.Widgets.Add(_treePanel);

		_desktop.Root = root;
	}

	private bool IsMouseOverGui()
	{
		return _desktop?.IsMouseOverGUI == true;
	}

	/// <summary>
	/// Toggles mouse lock. While locked, the cursor is hidden and re-centred each frame so
	/// horizontal motion turns the character and vertical motion pitches the camera.
	/// </summary>
	private void ToggleMouseLock()
	{
		_mouseLocked = !_mouseLocked;
		IsMouseVisible = !_mouseLocked;
		_controlsPanel?.SetMouseLocked(_mouseLocked);

		if (_mouseLocked)
		{
			Mouse.SetPosition(
				GraphicsDevice.Viewport.Width / 2,
				GraphicsDevice.Viewport.Height / 2);
			_previousMouse = Mouse.GetState();
		}
	}

	/// <summary>
	/// Mouse-look while locked. Horizontal motion turns the character, vertical motion pitches
	/// the camera around it like a third-person game. The cursor is re-centred every frame.
	/// </summary>
	private void TurnFromMouse()
	{
		MouseState mouse = Mouse.GetState();
		int centerX = GraphicsDevice.Viewport.Width / 2;
		int centerY = GraphicsDevice.Viewport.Height / 2;

		int deltaX = mouse.X - _previousMouse.X;
		int deltaY = mouse.Y - _previousMouse.Y;

		if (deltaX != 0)
		{
			_controller?.Turn(-deltaX * TurnPerPixel);
		}

		if (deltaY != 0)
		{
			_camera.AdjustPitch(deltaY);
		}

		Mouse.SetPosition(centerX, centerY);
		_previousMouse = Mouse.GetState();
	}

	private static Vector2 GetMoveInput(KeyboardState keyboard)
	{
		var input = Vector2.Zero;

		if (keyboard.IsKeyDown(Keys.W))
		{
			input.Y += 1f;
		}

		if (keyboard.IsKeyDown(Keys.S))
		{
			input.Y -= 1f;
		}

		if (keyboard.IsKeyDown(Keys.A))
		{
			input.X -= 1f;
		}

		if (keyboard.IsKeyDown(Keys.D))
		{
			input.X += 1f;
		}

		return input;
	}

	private void UpdateStats()
	{
		long now = Stopwatch.GetTimestamp();

		if (_lastFrameTimestamp != 0)
		{
			double frameTimeMs = Stopwatch.GetElapsedTime(_lastFrameTimestamp, now)
				.TotalMilliseconds;
			_smoothedFrameTimeMs = _smoothedFrameTimeMs <= 0
				? frameTimeMs
				: _smoothedFrameTimeMs * 0.9 + frameTimeMs * 0.1;
		}

		_lastFrameTimestamp = now;

		if (_statsPanel is null)
		{
			return;
		}

		int drawCalls = _renderer?.Statistics.DrawCalls ?? 0;
		int triangles = _renderer?.Statistics.Triangles ?? 0;
		int effectSwitches = _renderer?.Statistics.EffectSwitches ?? 0;
		double fps = _smoothedFrameTimeMs > 0 ? 1000.0 / _smoothedFrameTimeMs : 0.0;

		_statsPanel.SetValues(fps, _smoothedFrameTimeMs, drawCalls, triangles, effectSwitches);
	}

	private void UpdateTreePanel()
	{
		if (_treePanel is null || _controller is null)
		{
			return;
		}

		// CurrentTree, so the panel shows the crossfade blend (outgoing and incoming layers) while
		// a transition runs, then the settled clip once it ends.
		AnimationTreeNode? tree = _controller.AnimationTree;
		_treePanel.UpdateTree(tree);
		_treePanel.SetTime(tree, _controller.AnimationTime);
	}
}
