using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.SceneGraph.Water;

namespace Nursia.Effects;

/// <summary>
/// Water surface effect with animated normal-map ripples, Fresnel sky reflection, sun specular,
/// depth-based shoreline blending, and screen-map refraction.
/// </summary>
public sealed class WaterEffect : BaseEffect
{
	[Flags]
	private enum DirtyFlags
	{
		None = 0,
		World = 1 << 0,
		ViewProjection = 1 << 1,
		CameraPosition = 1 << 2,
		ClipPlanes = 1 << 3,
		Lighting = 1 << 4,
		SkyColors = 1 << 5,
		Time = 1 << 6,
		EdgeFactor = 1 << 7,
		Settings = 1 << 8,
		SceneDepth = 1 << 9,
		ScreenMap = 1 << 10,
		All = World | ViewProjection | CameraPosition | ClipPlanes | Lighting | SkyColors
			| Time | EdgeFactor | Settings | SceneDepth | ScreenMap
	}

	private readonly Texture2D _lakeNormalTexture;
	private readonly Texture2D _oceanNormalTexture;
	private readonly EffectParameter _worldParam;
	private readonly EffectParameter _viewProjectionParam;
	private readonly EffectParameter _cameraPositionParam;
	private readonly EffectParameter _sunDirectionParam;
	private readonly EffectParameter _sunColorParam;
	private readonly EffectParameter _waterTintParam;
	private readonly EffectParameter _waterColorParam;
	private readonly EffectParameter _skyHorizonColorParam;
	private readonly EffectParameter _skyZenithColorParam;
	private readonly EffectParameter _elapsedTimeParam;
	private readonly EffectParameter _waveStrengthParam;
	private readonly EffectParameter _specularPowerParam;
	private readonly EffectParameter _nearPlaneParam;
	private readonly EffectParameter _farPlaneParam;
	private readonly EffectParameter _edgeFactorParam;
	private readonly EffectParameter _murkinessStartParam;
	private readonly EffectParameter _murkinessFactorParam;
	private readonly EffectParameter _normalTilingParam;
	private readonly EffectParameter _sceneDepthParam;
	private readonly EffectParameter _screenMapParam;
	private readonly EffectParameter _normalMapParam;

	private Matrix _world = Matrix.Identity;
	private Matrix _view = Matrix.Identity;
	private Matrix _projection = Matrix.Identity;
	private Vector3 _cameraPosition;
	private Vector3 _lightDirection = Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f));
	private Vector3 _lightColor = Vector3.One;
	private Vector3 _skyHorizonColor = new(0.62f, 0.78f, 0.92f);
	private Vector3 _skyZenithColor = new(0.12f, 0.34f, 0.72f);
	private Vector3 _waterTint = new(0.85f, 0.93f, 0.97f);
	private Vector3 _waterColor = new(0.06f, 0.25f, 0.33f);
	private WaterNormalMap _normalMap = WaterNormalMap.Ocean;
	private Texture2D? _sceneDepth;
	private Texture2D? _screenMap;
	private float _elapsedTime;
	private float _waveStrength = 1f;
	private float _specularPower = 128f;
	private float _nearPlane = 0.1f;
	private float _farPlane = 200f;
	private float _edgeFactor = 1f;
	private float _murkinessStart = 1f;
	private float _murkinessFactor = 8f;
	private float _normalTiling = 0.09f;
	private bool _texturesDisposed;
	private DirtyFlags dirtyFlags = DirtyFlags.All;

	/// <summary>
	/// Initializes a new instance of the <see cref="WaterEffect"/> class.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Nrs.Game"/> has not been set.
	/// </exception>
	public WaterEffect()
		: base(LoadEffect())
	{
		_lakeNormalTexture = LoadTexture("water_lake_normal.png");
		_oceanNormalTexture = LoadTexture("water_ocean_normal.png");

		BlendState = BlendState.NonPremultiplied;
		RequiresScreenBuffer = true;
		RequiresDepthBuffer = true;
		_worldParam = GetParameter("World");
		_viewProjectionParam = GetParameter("ViewProjection");
		_cameraPositionParam = GetParameter("CameraPosition");
		_sunDirectionParam = GetParameter("SunDirection");
		_sunColorParam = GetParameter("SunColor");
		_waterTintParam = GetParameter("WaterTint");
		_waterColorParam = GetParameter("WaterColor");
		_skyHorizonColorParam = GetParameter("SkyHorizonColor");
		_skyZenithColorParam = GetParameter("SkyZenithColor");
		_elapsedTimeParam = GetParameter("ElapsedTime");
		_waveStrengthParam = GetParameter("WaveStrength");
		_specularPowerParam = GetParameter("SpecularPower");
		_nearPlaneParam = GetParameter("NearPlane");
		_farPlaneParam = GetParameter("FarPlane");
		_edgeFactorParam = GetParameter("EdgeFactor");
		_murkinessStartParam = GetParameter("MurkinessStart");
		_murkinessFactorParam = GetParameter("MurkinessFactor");
		_normalTilingParam = GetParameter("NormalTiling");
		_sceneDepthParam = GetParameter("SceneDepthMap");
		_screenMapParam = GetParameter("ScreenMap");
		_normalMapParam = GetParameter("NormalMap");
	}

	/// <inheritdoc/>
	public Matrix World
	{
		get => _world;
		set
		{
			_world = value;
			dirtyFlags |= DirtyFlags.World;
		}
	}

	/// <inheritdoc/>
	public Matrix View
	{
		get => _view;
		set
		{
			_view = value;
			dirtyFlags |= DirtyFlags.ViewProjection;
		}
	}

	/// <inheritdoc/>
	public Matrix Projection
	{
		get => _projection;
		set
		{
			_projection = value;
			dirtyFlags |= DirtyFlags.ViewProjection;
		}
	}

	/// <inheritdoc/>
	public Vector3 CameraPosition
	{
		get => _cameraPosition;
		set
		{
			_cameraPosition = value;
			dirtyFlags |= DirtyFlags.CameraPosition;
		}
	}

	/// <inheritdoc/>
	/// <exception cref="ArgumentException">
	/// The assigned value is <see cref="Vector3.Zero"/>.
	/// </exception>
	public Vector3 LightDirection
	{
		get => _lightDirection;
		set
		{
			if (value == Vector3.Zero)
			{
				throw new ArgumentException("Light direction cannot be zero.", nameof(value));
			}

			_lightDirection = Vector3.Normalize(value);
			dirtyFlags |= DirtyFlags.Lighting;
		}
	}

	/// <inheritdoc/>
	public Vector3 LightColor
	{
		get => _lightColor;
		set
		{
			_lightColor = value;
			dirtyFlags |= DirtyFlags.Lighting;
		}
	}

	/// <inheritdoc/>
	public Vector3 AmbientLightColor { get; set; } = new(0.35f);

	/// <summary>
	/// Gets or sets the sky color at the horizon.
	/// </summary>
	public Vector3 SkyHorizonColor
	{
		get => _skyHorizonColor;
		set
		{
			_skyHorizonColor = value;
			dirtyFlags |= DirtyFlags.SkyColors;
		}
	}

	/// <summary>
	/// Gets or sets the sky color at the zenith.
	/// </summary>
	public Vector3 SkyZenithColor
	{
		get => _skyZenithColor;
		set
		{
			_skyZenithColor = value;
			dirtyFlags |= DirtyFlags.SkyColors;
		}
	}

	/// <summary>
	/// Gets or sets the elapsed animation time in seconds.
	/// </summary>
	public float Time
	{
		get => _elapsedTime;
		set
		{
			_elapsedTime = value;
			dirtyFlags |= DirtyFlags.Time;
		}
	}

	/// <summary>
	/// Gets or sets the water depth over which the shoreline fades from transparent to opaque.
	/// </summary>
	public float EdgeFactor
	{
		get => _edgeFactor;
		set
		{
			_edgeFactor = value;
			dirtyFlags |= DirtyFlags.EdgeFactor;
		}
	}

	/// <summary>
	/// Gets or sets the camera near plane.
	/// </summary>
	public float NearPlane
	{
		get => _nearPlane;
		set
		{
			_nearPlane = value;
			dirtyFlags |= DirtyFlags.ClipPlanes;
		}
	}

	/// <summary>
	/// Gets or sets the camera far plane.
	/// </summary>
	public float FarPlane
	{
		get => _farPlane;
		set
		{
			_farPlane = value;
			dirtyFlags |= DirtyFlags.ClipPlanes;
		}
	}

	/// <summary>
	/// Gets or sets the projected-depth texture used for shoreline and murkiness calculations.
	/// </summary>
	public Texture2D? DepthBuffer
	{
		get => _sceneDepth;
		set
		{
			if (ReferenceEquals(_sceneDepth, value))
			{
				return;
			}

			_sceneDepth = value;
			dirtyFlags |= DirtyFlags.SceneDepth;
		}
	}

	/// <summary>
	/// Gets or sets the opaque scene copy used for water refraction.
	/// </summary>
	public Texture2D? ScreenBuffer
	{
		get => _screenMap;
		set
		{
			if (ReferenceEquals(_screenMap, value))
			{
				return;
			}

			_screenMap = value;
			dirtyFlags |= DirtyFlags.ScreenMap;
		}
	}

	/// <summary>
	/// Applies the appearance settings of the water node about to be drawn.
	/// </summary>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="settings"/> is <see langword="null"/>.
	/// </exception>
	public void ApplySettings(WaterSettings settings)
	{
		ArgumentNullException.ThrowIfNull(settings);

		_normalMap = settings.NormalMap;
		_waterTint = settings.WaterTint;
		_waterColor = settings.WaterColor;
		_murkinessStart = settings.MurkinessStart;
		_murkinessFactor = settings.MurkinessFactor;
		_waveStrength = settings.WaveStrength;
		_specularPower = settings.SpecularPower;
		_normalTiling = settings.NormalTiling;
		dirtyFlags |= DirtyFlags.Settings;
	}

	/// <inheritdoc/>
	public override void SetEffectParameters(EffectParameters parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);

		View = parameters.View;
		Projection = parameters.Projection;
		CameraPosition = parameters.CameraPosition;
		LightDirection = parameters.LightDirection;
		LightColor = parameters.LightColor;
		AmbientLightColor = parameters.AmbientLightColor;
		DepthBuffer = parameters.DepthBuffer;
		ScreenBuffer = parameters.ScreenBuffer;
	}

	/// <inheritdoc/>
	public override void SetInstanceParameters(InstanceParameters parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);

		World = parameters.World;
	}

	/// <inheritdoc/>
	protected override void OnApply()
	{
		base.OnApply();

		if ((dirtyFlags & DirtyFlags.World) != 0)
		{
			_worldParam.SetValue(_world);
			dirtyFlags &= ~DirtyFlags.World;
		}

		if ((dirtyFlags & DirtyFlags.ViewProjection) != 0)
		{
			_viewProjectionParam.SetValue(_view * _projection);
			dirtyFlags &= ~DirtyFlags.ViewProjection;
		}

		if ((dirtyFlags & DirtyFlags.CameraPosition) != 0)
		{
			_cameraPositionParam.SetValue(_cameraPosition);
			dirtyFlags &= ~DirtyFlags.CameraPosition;
		}

		if ((dirtyFlags & DirtyFlags.ClipPlanes) != 0)
		{
			_nearPlaneParam.SetValue(_nearPlane);
			_farPlaneParam.SetValue(_farPlane);
			dirtyFlags &= ~DirtyFlags.ClipPlanes;
		}

		if ((dirtyFlags & DirtyFlags.Lighting) != 0)
		{
			_sunDirectionParam.SetValue(Vector3.Normalize(-_lightDirection));
			_sunColorParam.SetValue(_lightColor);
			dirtyFlags &= ~DirtyFlags.Lighting;
		}

		if ((dirtyFlags & DirtyFlags.SkyColors) != 0)
		{
			_skyHorizonColorParam.SetValue(_skyHorizonColor);
			_skyZenithColorParam.SetValue(_skyZenithColor);
			dirtyFlags &= ~DirtyFlags.SkyColors;
		}

		if ((dirtyFlags & DirtyFlags.Time) != 0)
		{
			_elapsedTimeParam.SetValue(_elapsedTime);
			dirtyFlags &= ~DirtyFlags.Time;
		}

		if ((dirtyFlags & DirtyFlags.EdgeFactor) != 0)
		{
			_edgeFactorParam.SetValue(_edgeFactor);
			dirtyFlags &= ~DirtyFlags.EdgeFactor;
		}

		if ((dirtyFlags & DirtyFlags.Settings) != 0)
		{
			_waterTintParam.SetValue(_waterTint);
			_waterColorParam.SetValue(_waterColor);
			_murkinessStartParam.SetValue(_murkinessStart);
			_murkinessFactorParam.SetValue(_murkinessFactor);
			_waveStrengthParam.SetValue(_waveStrength);
			_specularPowerParam.SetValue(_specularPower);
			_normalTilingParam.SetValue(_normalTiling);
			_normalMapParam.SetValue(_normalMap == WaterNormalMap.Ocean ? _oceanNormalTexture : _lakeNormalTexture);
			dirtyFlags &= ~DirtyFlags.Settings;
		}

		if ((dirtyFlags & DirtyFlags.SceneDepth) != 0)
		{
			_sceneDepthParam.SetValue(_sceneDepth ?? Resources.WhiteTexture);
			dirtyFlags &= ~DirtyFlags.SceneDepth;
		}

		if ((dirtyFlags & DirtyFlags.ScreenMap) != 0)
		{
			_screenMapParam.SetValue(_screenMap ?? Resources.WhiteTexture);
			dirtyFlags &= ~DirtyFlags.ScreenMap;
		}
	}

	/// <inheritdoc/>
	protected override void Dispose(bool disposing)
	{
		if (disposing && !_texturesDisposed)
		{
			_texturesDisposed = true;
			_lakeNormalTexture.Dispose();
			_oceanNormalTexture.Dispose();
		}

		base.Dispose(disposing);
	}

	private EffectParameter GetParameter(string name)
	{
		return Parameters[name]
			?? throw new InvalidOperationException($"Effect parameter '{name}' was not found.");
	}

	private static Texture2D LoadTexture(string fileName)
	{
		var assembly = typeof(WaterEffect).Assembly;
		using Stream? stream = assembly.GetManifestResourceStream($"Resources.Textures.{fileName}");
		if (stream is null)
		{
			throw new InvalidOperationException($"Embedded texture 'Resources.Textures.{fileName}' was not found.");
		}

		return Texture2D.FromStream(Nrs.GraphicsDevice, stream);
	}

	private static Effect LoadEffect()
	{
		return EffectsAssets.LoadEffect("Water.efb");
	}
}
