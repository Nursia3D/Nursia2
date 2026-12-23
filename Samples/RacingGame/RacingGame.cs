using System.Diagnostics;
using AssetManagementBase;
using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Myra;
using Nursia;
using Nursia.Graphics;
using Nursia.SceneGraph;
using Nursia.SceneGraph.Landscape;
using Nursia.SceneGraph.Water;

namespace RacingGame;

internal sealed class RacingGame : Game
{
	private const float FixedTimeStep = 1f / 120f;
	private const int MaxPhysicsStepsPerFrame = 8;
	private const int TreeCount = 3200;
	private const int TreeChunkCount = 4;
	private const float TreeChunkSize = Track.TerrainWorldSize / TreeChunkCount;
	private const float CountdownDuration = 3f;
	private const float GoDisplayDuration = 0.8f;
	private const float GamepadStickDeadZone = 0.18f;
	private const float GamepadTriggerDeadZone = 0.12f;

	private static readonly Color ClearColor = new(136, 176, 218);

	private readonly GraphicsDeviceManager _graphics;
	private readonly CommandLineOptions _options;
	private readonly Track _track = new();
	private readonly ChaseCamera _chaseCamera = new();
	private readonly List<Texture2D> _textures = [];
	private readonly List<InstancedMeshNode> _treeInstances = [];
	private readonly List<OpponentCar> _opponents = [];
	private ModelNode? _startMarkerNode;

	private static readonly OpponentDefinition[] OpponentDefinitions =
	[
		new(new Vector4(0.06f, 0.24f, 0.82f, 1f), 6f, -3.8f, 23.6f),
		new(new Vector4(0.92f, 0.68f, 0.06f, 1f), 6f, 3.8f, 22.9f),
		new(new Vector4(0.08f, 0.62f, 0.22f, 1f), 12f, -3.8f, 22.1f),
		new(new Vector4(0.48f, 0.16f, 0.78f, 1f), 12f, 3.8f, 21.3f),
		new(new Vector4(0.05f, 0.65f, 0.72f, 1f), 18f, 0f, 20.6f)
	];

	private AssetManager? _assetManager;
	private DrModel? _carModel;
	private DrModel? _startMarkerModel;
	private DrModel? _pineTreeModel;
	private DrModel? _broadleafTreeModel;
	private Scene? _scene;
	private TerrainNode? _terrain;
	private WaterNode? _water;
	private PhysicsCar? _car;
	private CarVisual? _carVisual;
	private Renderer? _renderer;
	private GameUi? _ui;

	private float _physicsAccumulator;
	private float _steering;
	private float _flipTimer;
	private float _lapTime;
	private float _bestLap = float.PositiveInfinity;
	private float _lastProgress;
	private float _playerRaceDistance;
	private float _elapsedTime;
	private float _countdownRemaining = CountdownDuration;
	private float _goDisplayRemaining;
	private bool _raceStarted;
	private bool _hasStartedLap;
	private bool _hasLastProgress;
	private bool _resetWasDown;
	private long _lastFrameTimestamp;
	private double _smoothedFrameTimeMs;
	private int _lap = 1;
	private int _drawFrame;

	public RacingGame(CommandLineOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);

		_options = options;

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

		IsMouseVisible = true;
		Window.AllowUserResizing = true;
		Window.Title = "Nursia Racing - WASD/Gamepad: drive, Space/A: handbrake, R/Y: reset, Esc/Back: exit";
	}

	protected override void LoadContent()
	{
		_assetManager = AssetManager.CreateFileAssetManager(
			Path.Combine(AppContext.BaseDirectory, "Assets"));
		_carModel = _assetManager.LoadDrModel(Nrs.GraphicsDevice, "Models/car.glb");
		_startMarkerModel = _assetManager.LoadDrModel(Nrs.GraphicsDevice, "Models/start_marker.glb");
		_pineTreeModel = _assetManager.LoadDrModel(Nrs.GraphicsDevice, "Models/tree_pine.glb");
		_broadleafTreeModel = _assetManager.LoadDrModel(Nrs.GraphicsDevice, "Models/tree_broadleaf.glb");

		var environment = new RenderEnvironment
		{
			SkyEnabled = true,
			LightDirection = new Vector3(-0.42f, -1f, 0.32f),
			LightColor = new Vector3(1f, 0.96f, 0.88f),
			AmbientLightColor = new Vector3(0.36f, 0.38f, 0.42f),
			FogEnabled = true,
			FogStart = 650f,
			FogEnd = 2300f,
			SkyZenithColor = new Vector3(0.09f, 0.29f, 0.68f),
			SkyHorizonColor = new Vector3(0.66f, 0.79f, 0.91f),
			SkyGroundColor = new Vector3(0.24f, 0.29f, 0.31f)
		};
		environment.FogColor = environment.SkyHorizonColor;

		_scene = new Scene { Environment = environment };
		_terrain = TerrainFactory.Create(Nrs.GraphicsDevice, _track, _textures);
		_scene.Root.AddChild(_terrain);

		_water = new WaterNode(900f, 900f, new WaterSettings
		{
			NormalMap = WaterNormalMap.Lake,
			WaterTint = new Vector3(0.85f, 0.94f, 0.93f),
			WaterColor = new Vector3(0.035f, 0.18f, 0.22f),
			MurkinessStart = 1.2f,
			MurkinessFactor = 7f,
			WaveStrength = 0.35f,
			SpecularPower = 140f,
			NormalTiling = 0.22f
		})
		{
			LocalTransform = Matrix.CreateTranslation(0f, Track.WaterLevel, 0f)
		};
		_scene.Root.AddChild(_water);

		_startMarkerNode = new ModelNode(new DrModelInstance(_startMarkerModel));
		_startMarkerNode.LocalTransform = CreateStartMarkerTransform(_track.GetStartLocation());
		_scene.Root.AddChild(_startMarkerNode);

		CreateTrees();

		_car = new PhysicsCar(_track, _terrain.HeightField);
		_carVisual = new CarVisual(_carModel);
		_scene.Root.AddChild(_carVisual.Root);
		_carVisual.Update(_car, 0f);
		CreateOpponents();

		foreach (OpponentCar opponent in _opponents)
		{
			_car.AddObstacle(opponent.Position, opponent.Orientation);
		}

		_renderer = new Renderer();
		_ui = new GameUi();

		_chaseCamera.Update(
			_car.Position,
			_car.Forward,
			0f,
			GraphicsDevice.Viewport.AspectRatio);
		_lastProgress = 0f;
		_hasLastProgress = false;
	}

	protected override void Update(GameTime gameTime)
	{
		if (_car is null || _carVisual is null)
		{
			return;
		}

		KeyboardState keyboard = Keyboard.GetState();
		GamePadState gamepad = GamePad.GetState(PlayerIndex.One, GamePadDeadZone.None);
		if (keyboard.IsKeyDown(Keys.Escape) || gamepad.Buttons.Back == ButtonState.Pressed)
		{
			Exit();
			return;
		}

		float deltaSeconds = MathF.Min((float)gameTime.ElapsedGameTime.TotalSeconds, 0.1f);
		_elapsedTime += deltaSeconds;
		UpdateCountdown(deltaSeconds);

		bool resetDown = keyboard.IsKeyDown(Keys.R) || gamepad.Buttons.Y == ButtonState.Pressed;
		if (resetDown && !_resetWasDown)
		{
			ResetCar();
		}
		_resetWasDown = resetDown;

		CarInput rawInput = CarInput.Idle;
		if (_raceStarted)
		{
			rawInput = _options.Autopilot ? ComputeAutopilotInput() : ReadInput(keyboard, gamepad);
		}

		float steerBlend = deltaSeconds > 0f
			? 1f - MathF.Exp(-12f * deltaSeconds)
			: 1f;
		_steering += (rawInput.Steer - _steering) * steerBlend;
		CarInput input = rawInput with { Steer = _steering };

		float opponentDelta = _raceStarted ? deltaSeconds : 0f;
		for (int i = 0; i < _opponents.Count; ++i)
		{
			OpponentCar opponent = _opponents[i];
			opponent.Update(opponentDelta, _track, _elapsedTime);
			_car.SetObstaclePose(i, opponent.Position, opponent.Orientation, opponent.LinearVelocity);
		}

		_physicsAccumulator += deltaSeconds;
		int steps = 0;
		while (_physicsAccumulator >= FixedTimeStep && steps < MaxPhysicsStepsPerFrame)
		{
			_car.Step(FixedTimeStep, input);
			_physicsAccumulator -= FixedTimeStep;
			++steps;
		}

		if (steps >= MaxPhysicsStepsPerFrame)
		{
			_physicsAccumulator = 0f;
		}

		if (_raceStarted)
		{
			UpdateRaceProgress(deltaSeconds);
		}

		UpdateAutoReset(deltaSeconds);
		_carVisual.Update(_car, deltaSeconds);

		if (_water is not null)
		{
			_water.Time = (float)gameTime.TotalGameTime.TotalSeconds;
		}

		_chaseCamera.Update(
			_car.Position,
			_car.Forward,
			deltaSeconds,
			GraphicsDevice.Viewport.AspectRatio);

		base.Update(gameTime);
	}

	protected override void Draw(GameTime gameTime)
	{
		if (_scene is not null && _renderer is not null && _car is not null)
		{
			_chaseCamera.Update(
				_car.Position,
				_car.Forward,
				0f,
				GraphicsDevice.Viewport.AspectRatio);

			_renderer.Begin(_chaseCamera.Camera, _scene.Environment);
			try
			{
				_renderer.Clear(ClearColor);
				_scene.Render(_renderer);
			}
			finally
			{
				_renderer.End();
			}

			UpdateUi();
			_ui?.Render();
		}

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
		_ui?.Dispose();
		_ui = null;

		_renderer?.Dispose();
		_renderer = null;

		_startMarkerNode?.Dispose();
		_startMarkerNode = null;

		foreach (OpponentCar opponent in _opponents)
		{
			opponent.Dispose();
		}

		_opponents.Clear();

		_carVisual?.Dispose();
		_carVisual = null;

		_car?.Dispose();
		_car = null;

		foreach (InstancedMeshNode treeNode in _treeInstances)
		{
			treeNode.Dispose();
		}

		_treeInstances.Clear();

		DisposeModel(_carModel);
		_carModel = null;
		DisposeModel(_startMarkerModel);
		_startMarkerModel = null;
		DisposeModel(_pineTreeModel);
		_pineTreeModel = null;
		DisposeModel(_broadleafTreeModel);
		_broadleafTreeModel = null;

		_water?.Dispose();
		_water = null;

		_terrain?.Dispose();
		_terrain = null;

		foreach (Texture2D texture in _textures)
		{
			texture.Dispose();
		}

		_textures.Clear();
		_assetManager?.Unload();
		_assetManager = null;
		_scene = null;

		base.UnloadContent();
	}

	private void UpdateCountdown(float deltaSeconds)
	{
		if (!_raceStarted)
		{
			_countdownRemaining -= deltaSeconds;
			if (_countdownRemaining <= 0f)
			{
				_countdownRemaining = 0f;
				_raceStarted = true;
				_goDisplayRemaining = GoDisplayDuration;
			}
		}
		else if (_goDisplayRemaining > 0f)
		{
			_goDisplayRemaining = MathF.Max(0f, _goDisplayRemaining - deltaSeconds);
		}
	}

	private static Matrix CreateStartMarkerTransform(TrackLocation location)
	{
		Vector3 forward = Vector3.Normalize(location.Tangent);
		Vector3 right = Vector3.Cross(forward, Vector3.Up);
		right = right.LengthSquared() > 1e-6f ? Vector3.Normalize(right) : Vector3.Right;
		Vector3 up = Vector3.Normalize(Vector3.Cross(right, forward));

		var orientation = new Matrix(
			right.X, right.Y, right.Z, 0f,
			up.X, up.Y, up.Z, 0f,
			-forward.X, -forward.Y, -forward.Z, 0f,
			0f, 0f, 0f, 1f);
		return orientation * Matrix.CreateTranslation(location.Point);
	}

	private void CreateOpponents()
	{
		if (_carModel is null || _scene is null)
		{
			return;
		}

		for (int i = 0; i < OpponentDefinitions.Length; ++i)
		{
			OpponentDefinition definition = OpponentDefinitions[i];
			var opponent = new OpponentCar(
				_carModel,
				_track,
				definition.Color,
				definition.StartOffset,
				definition.LaneOffset,
				definition.BaseSpeed,
				i);
			_scene.Root.AddChild(opponent.Root);
			_opponents.Add(opponent);
		}
	}

	private void CreateTrees()
	{
		if (_pineTreeModel is null
			|| _broadleafTreeModel is null
			|| _terrain is null
			|| _scene is null)
		{
			return;
		}

		var pineChunks = new List<Matrix>?[TreeChunkCount, TreeChunkCount];
		var broadleafChunks = new List<Matrix>?[TreeChunkCount, TreeChunkCount];
		var random = new Random(1037);
		int placed = 0;
		int attempts = 0;

		while (placed < TreeCount && attempts < 70000)
		{
			++attempts;
			float x = (float)(random.NextDouble() * 920.0 - 460.0);
			float z = (float)(random.NextDouble() * 920.0 - 460.0);
			if (MathF.Sqrt(x * x + z * z) < 265f)
			{
				continue;
			}

			TrackLocation location = _track.Nearest(x, z);
			if (location.Distance < 27f)
			{
				continue;
			}

			float height = _terrain.GetHeight(x, z);
			if (height < Track.WaterLevel + 2.5f)
			{
				continue;
			}

			float heightLeft = _terrain.GetHeight(x - 4f, z);
			float heightRight = _terrain.GetHeight(x + 4f, z);
			float heightDown = _terrain.GetHeight(x, z - 4f);
			float heightUp = _terrain.GetHeight(x, z + 4f);
			float slope = MathF.Sqrt(
				(heightRight - heightLeft) * (heightRight - heightLeft)
				+ (heightUp - heightDown) * (heightUp - heightDown)) / 8f;
			if (slope > 0.9f)
			{
				continue;
			}

			float speciesBias = MathF.Sin(x * 0.013f + z * 0.004f)
				+ MathF.Cos(z * 0.011f - x * 0.003f);
			bool pine = speciesBias > 0.15f
				? random.NextDouble() < 0.75
				: random.NextDouble() < 0.35;
			float scale = pine
				? 0.78f + (float)random.NextDouble() * 0.5f
				: 0.82f + (float)random.NextDouble() * 0.5f;
			float yaw = (float)(random.NextDouble() * MathF.Tau);
			Matrix transform = Matrix.CreateScale(scale)
				* Matrix.CreateRotationY(yaw)
				* Matrix.CreateTranslation(x, height - 0.2f, z);

			int chunkX = Math.Clamp(
				(int)((x + Track.TerrainHalfSize) / TreeChunkSize),
				0,
				TreeChunkCount - 1);
			int chunkZ = Math.Clamp(
				(int)((z + Track.TerrainHalfSize) / TreeChunkSize),
				0,
				TreeChunkCount - 1);

			List<Matrix>?[,] chunks = pine ? pineChunks : broadleafChunks;
			List<Matrix>? chunk = chunks[chunkX, chunkZ];
			if (chunk is null)
			{
				chunk = [];
				chunks[chunkX, chunkZ] = chunk;
			}

			chunk.Add(transform);
			++placed;
		}

		AddTreeChunks(pineChunks, _pineTreeModel);
		AddTreeChunks(broadleafChunks, _broadleafTreeModel);
	}

	private void AddTreeChunks(List<Matrix>?[,] chunks, DrModel model)
	{
		if (_scene is null)
		{
			return;
		}

		var parts = new List<DrModelMeshPart>();
		foreach (DrModelMesh mesh in model.Meshes)
		{
			parts.AddRange(mesh.MeshParts);
		}

		for (int chunkX = 0; chunkX < TreeChunkCount; ++chunkX)
		{
			for (int chunkZ = 0; chunkZ < TreeChunkCount; ++chunkZ)
			{
				List<Matrix>? chunk = chunks[chunkX, chunkZ];
				if (chunk is null)
				{
					continue;
				}

				foreach (DrModelMeshPart part in parts)
				{
					var node = new InstancedMeshNode(part);
					node.Instances.AddRange(chunk);
					_scene.Root.AddChild(node);
					_treeInstances.Add(node);
				}
			}
		}
	}

	private static void DisposeModel(DrModel? model)
	{
		if (model is null)
		{
			return;
		}

		foreach (DrModelMesh mesh in model.Meshes)
		{
			mesh.Dispose();
		}
	}

	private CarInput ReadInput(KeyboardState keyboard, GamePadState gamepad)
	{
		float throttle = 0f;
		if (keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Up))
		{
			throttle += 1f;
		}

		if (keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Down))
		{
			throttle -= 1f;
		}

		throttle += ApplyDeadZone(gamepad.Triggers.Right, GamepadTriggerDeadZone);
		throttle -= ApplyDeadZone(gamepad.Triggers.Left, GamepadTriggerDeadZone);
		throttle = Math.Clamp(throttle, -1f, 1f);

		float steer = 0f;
		if (keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left))
		{
			steer += 1f;
		}

		if (keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right))
		{
			steer -= 1f;
		}

		steer -= ApplyDeadZone(gamepad.ThumbSticks.Left.X, GamepadStickDeadZone);

		if (gamepad.DPad.Left == ButtonState.Pressed)
		{
			steer += 1f;
		}

		if (gamepad.DPad.Right == ButtonState.Pressed)
		{
			steer -= 1f;
		}

		steer = Math.Clamp(steer, -1f, 1f);

		bool handbrake = keyboard.IsKeyDown(Keys.Space)
			|| gamepad.Buttons.A == ButtonState.Pressed;

		return new CarInput(throttle, steer, handbrake);
	}

	private static float ApplyDeadZone(float value, float deadZone)
	{
		float magnitude = MathF.Abs(value);
		if (magnitude <= deadZone)
		{
			return 0f;
		}

		return MathF.Sign(value) * (magnitude - deadZone) / (1f - deadZone);
	}

	private CarInput ComputeAutopilotInput()
	{
		ArgumentNullException.ThrowIfNull(_car);

		Vector3 position = _car.Position;
		TrackLocation location = _track.Nearest(position.X, position.Z);
		float speed = _car.ForwardSpeed;
		float lookAhead = Math.Clamp(11f + MathF.Abs(speed) * 0.7f, 14f, 42f);
		TrackLocation target = _track.GetLocationAtDistance(location.DistanceAlong + lookAhead);

		Vector3 toTarget = target.Point - position;
		toTarget.Y = 0f;
		if (toTarget.LengthSquared() < 1e-6f)
		{
			toTarget = target.Tangent;
			toTarget.Y = 0f;
		}

		if (toTarget.LengthSquared() < 1e-6f)
		{
			return CarInput.Idle;
		}

		toTarget.Normalize();

		Vector3 forward = _car.Forward;
		forward.Y = 0f;
		if (forward.LengthSquared() < 1e-6f)
		{
			forward = Vector3.Forward;
		}
		else
		{
			forward.Normalize();
		}

		float dot = Vector3.Dot(forward, toTarget);
		float crossY = forward.Z * toTarget.X - forward.X * toTarget.Z;
		float error = MathF.Atan2(crossY, dot);
		float steer = Math.Clamp(error * 2.4f, -1f, 1f);

		float throttle = 1f;
		if (MathF.Abs(error) > 0.2f && speed > 11f)
		{
			throttle = -0.85f;
		}
		else if (MathF.Abs(error) > 0.1f)
		{
			throttle = 0.45f;
		}

		if (speed > 27f)
		{
			throttle = MathF.Min(throttle, 0.2f);
		}

		return new CarInput(throttle, steer, false);
	}

	private void UpdateRaceProgress(float deltaSeconds)
	{
		if (_car is null)
		{
			return;
		}

		_lapTime += deltaSeconds;
		TrackLocation location = _track.Nearest(_car.Position.X, _car.Position.Z);
		float progress = _track.NormalizeProgress(location.DistanceAlong);

		if (_hasLastProgress)
		{
			bool wrapped = _lastProgress > _track.TotalLength * 0.85f
				&& progress < _track.TotalLength * 0.15f;
			float forwardSpeed = Vector3.Dot(_car.LinearVelocity, location.Tangent);
			if (wrapped && forwardSpeed > 0f)
			{
				if (_hasStartedLap)
				{
					if (_lapTime < _bestLap)
					{
						_bestLap = _lapTime;
					}

					++_lap;
					_lapTime = 0f;
				}
				else
				{
					_hasStartedLap = true;
				}
			}
		}

		_lastProgress = progress;
		_playerRaceDistance = _hasStartedLap
			? (_lap - 1) * _track.TotalLength + progress + Track.StartGridBackDistance
			: progress - _track.TotalLength + Track.StartGridBackDistance;
		_hasLastProgress = true;
	}

	private void UpdateAutoReset(float deltaSeconds)
	{
		if (_car is null)
		{
			return;
		}

		Vector3 position = _car.Position;
		bool inWater = position.Y < Track.WaterLevel + 0.5f;
		bool outsideTerrain = MathF.Abs(position.X) > Track.TerrainHalfSize + 24f
			|| MathF.Abs(position.Z) > Track.TerrainHalfSize + 24f
			|| position.Y < -30f;
		bool flipped = _car.IsFlipped;
		_flipTimer = flipped ? _flipTimer + deltaSeconds : 0f;

		if (inWater || outsideTerrain || _flipTimer > 1.2f)
		{
			ResetCar();
		}
	}

	private void ResetCar()
	{
		if (_car is null)
		{
			return;
		}

		_car.ResetToNearestTrack();
		_carVisual?.Reset();
		_chaseCamera.Reset();
		_physicsAccumulator = 0f;
		_steering = 0f;
		_flipTimer = 0f;
		_hasLastProgress = false;
	}

	private void UpdateUi()
	{
		long now = Stopwatch.GetTimestamp();
		if (_lastFrameTimestamp != 0)
		{
			double frameTimeMs = Stopwatch.GetElapsedTime(_lastFrameTimestamp, now).TotalMilliseconds;
			_smoothedFrameTimeMs = _smoothedFrameTimeMs <= 0.0
				? frameTimeMs
				: _smoothedFrameTimeMs * 0.9 + frameTimeMs * 0.1;
		}

		_lastFrameTimestamp = now;

		if (_ui is null)
		{
			return;
		}

		double fps = _smoothedFrameTimeMs > 0.0 ? 1000.0 / _smoothedFrameTimeMs : 0.0;
		RenderStatistics? statistics = _renderer?.Statistics;
		int position = 1;
		foreach (OpponentCar opponent in _opponents)
		{
			if (opponent.RaceDistance > _playerRaceDistance)
			{
				++position;
			}
		}

		string? countdownText = null;
		if (!_raceStarted)
		{
			int seconds = Math.Max(1, (int)MathF.Ceiling(_countdownRemaining));
			countdownText = seconds.ToString();
		}
		else if (_goDisplayRemaining > 0f)
		{
			countdownText = "GO!";
		}

		_ui.Update(
			fps,
			_smoothedFrameTimeMs,
			statistics?.DrawCalls ?? 0,
			statistics?.Triangles ?? 0,
			statistics?.EffectSwitches ?? 0,
			_car?.Position ?? Vector3.Zero,
			_car?.ForwardSpeed ?? 0f,
			_lap,
			_lapTime,
			_bestLap,
			position,
			_opponents.Count + 1,
			countdownText);
	}

	private readonly record struct OpponentDefinition(
		Vector4 Color,
		float StartOffset,
		float LaneOffset,
		float BaseSpeed);
}
