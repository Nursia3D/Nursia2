using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Procedural sky effect that renders a zenith-to-horizon gradient with sun haze and disc.
/// </summary>
public sealed class SkyEffect : BaseEffect
{
	[Flags]
	private enum DirtyFlags
	{
		None = 0,
		Camera = 1 << 0,
		Sun = 1 << 1,
		SkyColors = 1 << 2,
		SunSize = 1 << 3,
		AtmosphereStrength = 1 << 4,
		All = Camera | Sun | SkyColors | SunSize | AtmosphereStrength
	}

	private readonly EffectParameter _inverseViewProjectionParam;
	private readonly EffectParameter _cameraPositionParam;
	private readonly EffectParameter _sunDirectionParam;
	private readonly EffectParameter _sunColorParam;
	private readonly EffectParameter _zenithColorParam;
	private readonly EffectParameter _horizonColorParam;
	private readonly EffectParameter _groundColorParam;
	private readonly EffectParameter _sunSizeParam;
	private readonly EffectParameter _atmosphereStrengthParam;

	private Matrix _inverseViewProjection = Matrix.Identity;
	private Vector3 _cameraPosition;
	private Vector3 _sunDirection = Vector3.Normalize(new Vector3(0.5f, 1f, 0.4f));
	private Vector3 _sunColor = Vector3.One;
	private Vector3 _zenithColor = new(0.12f, 0.34f, 0.72f);
	private Vector3 _horizonColor = new(0.62f, 0.78f, 0.92f);
	private Vector3 _groundColor = new(0.22f, 0.26f, 0.30f);
	private float _sunSize = 0.012f;
	private float _atmosphereStrength = 1f;
	private DirtyFlags dirtyFlags = DirtyFlags.All;

	/// <summary>
	/// Initializes a new instance of the <see cref="SkyEffect"/> class.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Nrs.Game"/> has not been set.
	/// </exception>
	public SkyEffect()
		: base(LoadEffect())
	{
		_inverseViewProjectionParam = GetParameter("InverseViewProjection");
		_cameraPositionParam = GetParameter("CameraPosition");
		_sunDirectionParam = GetParameter("SunDirection");
		_sunColorParam = GetParameter("SunColor");
		_zenithColorParam = GetParameter("ZenithColor");
		_horizonColorParam = GetParameter("HorizonColor");
		_groundColorParam = GetParameter("GroundColor");
		_sunSizeParam = GetParameter("SunSize");
		_atmosphereStrengthParam = GetParameter("AtmosphereStrength");
	}

	/// <summary>
	/// Gets or sets the inverse view-projection matrix used to reconstruct view rays.
	/// </summary>
	public Matrix InverseViewProjection
	{
		get => _inverseViewProjection;
		set
		{
			_inverseViewProjection = value;
			dirtyFlags |= DirtyFlags.Camera;
		}
	}

	/// <summary>
	/// Gets or sets the world-space camera position.
	/// </summary>
	public Vector3 CameraPosition
	{
		get => _cameraPosition;
		set
		{
			_cameraPosition = value;
			dirtyFlags |= DirtyFlags.Camera;
		}
	}

	/// <summary>
	/// Gets or sets the normalized direction toward the sun.
	/// </summary>
	/// <exception cref="ArgumentException">
	/// The assigned value is <see cref="Vector3.Zero"/>.
	/// </exception>
	public Vector3 SunDirection
	{
		get => _sunDirection;
		set
		{
			if (value == Vector3.Zero)
			{
				throw new ArgumentException("Sun direction cannot be zero.", nameof(value));
			}

			_sunDirection = Vector3.Normalize(value);
			dirtyFlags |= DirtyFlags.Sun;
		}
	}

	/// <summary>
	/// Gets or sets the color of the sun.
	/// </summary>
	public Vector3 SunColor
	{
		get => _sunColor;
		set
		{
			_sunColor = value;
			dirtyFlags |= DirtyFlags.Sun;
		}
	}

	/// <summary>
	/// Gets or sets the sky color at the zenith.
	/// </summary>
	public Vector3 ZenithColor
	{
		get => _zenithColor;
		set
		{
			_zenithColor = value;
			dirtyFlags |= DirtyFlags.SkyColors;
		}
	}

	/// <summary>
	/// Gets or sets the sky color at the horizon.
	/// </summary>
	public Vector3 HorizonColor
	{
		get => _horizonColor;
		set
		{
			_horizonColor = value;
			dirtyFlags |= DirtyFlags.SkyColors;
		}
	}

	/// <summary>
	/// Gets or sets the sky color below the horizon.
	/// </summary>
	public Vector3 GroundColor
	{
		get => _groundColor;
		set
		{
			_groundColor = value;
			dirtyFlags |= DirtyFlags.SkyColors;
		}
	}

	/// <summary>
	/// Gets or sets the angular radius of the sun disc in radians.
	/// </summary>
	public float SunSize
	{
		get => _sunSize;
		set
		{
			_sunSize = value;
			dirtyFlags |= DirtyFlags.SunSize;
		}
	}

	/// <summary>
	/// Gets or sets the strength of the atmospheric haze and sun glow.
	/// </summary>
	public float AtmosphereStrength
	{
		get => _atmosphereStrength;
		set
		{
			_atmosphereStrength = value;
			dirtyFlags |= DirtyFlags.AtmosphereStrength;
		}
	}

	/// <inheritdoc/>
	public override void SetEffectParameters(EffectParameters parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);
	}

	/// <inheritdoc/>
	public override void SetInstanceParameters(InstanceParameters parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);
	}

	/// <inheritdoc/>
	protected override void OnApply()
	{
		base.OnApply();

		if ((dirtyFlags & DirtyFlags.Camera) != 0)
		{
			_inverseViewProjectionParam.SetValue(_inverseViewProjection);
			_cameraPositionParam.SetValue(_cameraPosition);
			dirtyFlags &= ~DirtyFlags.Camera;
		}

		if ((dirtyFlags & DirtyFlags.Sun) != 0)
		{
			_sunDirectionParam.SetValue(_sunDirection);
			_sunColorParam.SetValue(_sunColor);
			dirtyFlags &= ~DirtyFlags.Sun;
		}

		if ((dirtyFlags & DirtyFlags.SkyColors) != 0)
		{
			_zenithColorParam.SetValue(_zenithColor);
			_horizonColorParam.SetValue(_horizonColor);
			_groundColorParam.SetValue(_groundColor);
			dirtyFlags &= ~DirtyFlags.SkyColors;
		}

		if ((dirtyFlags & DirtyFlags.SunSize) != 0)
		{
			_sunSizeParam.SetValue(_sunSize);
			dirtyFlags &= ~DirtyFlags.SunSize;
		}

		if ((dirtyFlags & DirtyFlags.AtmosphereStrength) != 0)
		{
			_atmosphereStrengthParam.SetValue(_atmosphereStrength);
			dirtyFlags &= ~DirtyFlags.AtmosphereStrength;
		}
	}

	private EffectParameter GetParameter(string name)
	{
		return Parameters[name]
			?? throw new InvalidOperationException($"Effect parameter '{name}' was not found.");
	}

	private static Effect LoadEffect()
	{
		return EffectsAssets.LoadEffect("Sky.efb");
	}
}
