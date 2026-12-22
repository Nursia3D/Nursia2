using Microsoft.Xna.Framework;

namespace Nursia.Graphics;

/// <summary>
/// Holds environment settings used by the renderer.
/// </summary>
public class RenderEnvironment
{
	private Vector3 _lightDirection = Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f));
	private Vector3 _lightColor = Vector3.One;
	private Vector3 _ambientLightColor = new(0.35f);
	private bool _fogEnabled;
	private float _fogStart;
	private float _fogEnd = 1f;
	private Vector3 _fogColor;
	private bool _skyEnabled = true;
	private Vector3 _skyZenithColor = new(0.12f, 0.34f, 0.72f);
	private Vector3 _skyHorizonColor = new(0.62f, 0.78f, 0.92f);
	private Vector3 _skyGroundColor = new(0.22f, 0.26f, 0.30f);
	private float _skySunSize = 0.012f;
	private float _skyAtmosphereStrength = 1f;
	private bool _fxaaEnabled = true;

	/// <summary>
	/// Gets the default render environment.
	/// </summary>
	public static RenderEnvironment Default { get; } = new();

	/// <summary>
	/// Gets or sets the direction the direct light travels.
	/// </summary>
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
		}
	}

	/// <summary>
	/// Gets or sets the color of the direct light.
	/// </summary>
	public Vector3 LightColor
	{
		get => _lightColor;
		set => _lightColor = value;
	}

	/// <summary>
	/// Gets or sets the color of ambient lighting.
	/// </summary>
	public Vector3 AmbientLightColor
	{
		get => _ambientLightColor;
		set => _ambientLightColor = value;
	}

	/// <summary>
	/// Gets or sets whether fog is enabled.
	/// </summary>
	public bool FogEnabled
	{
		get => _fogEnabled;
		set => _fogEnabled = value;
	}

	/// <summary>
	/// Gets or sets the distance from the camera at which fogging begins.
	/// </summary>
	public float FogStart
	{
		get => _fogStart;
		set => _fogStart = value;
	}

	/// <summary>
	/// Gets or sets the distance from the camera at which fogging is fully applied.
	/// </summary>
	public float FogEnd
	{
		get => _fogEnd;
		set => _fogEnd = value;
	}

	/// <summary>
	/// Gets or sets the color of the fog.
	/// </summary>
	public Vector3 FogColor
	{
		get => _fogColor;
		set => _fogColor = value;
	}

	/// <summary>
	/// Gets or sets whether the procedural sky is rendered.
	/// </summary>
	public bool SkyEnabled
	{
		get => _skyEnabled;
		set => _skyEnabled = value;
	}

	/// <summary>
	/// Gets or sets the sky color at the zenith.
	/// </summary>
	public Vector3 SkyZenithColor
	{
		get => _skyZenithColor;
		set => _skyZenithColor = value;
	}

	/// <summary>
	/// Gets or sets the sky color at the horizon.
	/// </summary>
	public Vector3 SkyHorizonColor
	{
		get => _skyHorizonColor;
		set => _skyHorizonColor = value;
	}

	/// <summary>
	/// Gets or sets the sky color below the horizon.
	/// </summary>
	public Vector3 SkyGroundColor
	{
		get => _skyGroundColor;
		set => _skyGroundColor = value;
	}

	/// <summary>
	/// Gets or sets the angular radius of the sun disc in radians.
	/// </summary>
	public float SkySunSize
	{
		get => _skySunSize;
		set => _skySunSize = value;
	}

	/// <summary>
	/// Gets or sets the strength of the atmospheric haze and sun glow.
	/// </summary>
	public float SkyAtmosphereStrength
	{
		get => _skyAtmosphereStrength;
		set => _skyAtmosphereStrength = value;
	}

	/// <summary>
	/// Gets or sets whether FXAA post-processing is applied when presenting the frame.
	/// </summary>
	public bool FxaaEnabled
	{
		get => _fxaaEnabled;
		set => _fxaaEnabled = value;
	}
}
