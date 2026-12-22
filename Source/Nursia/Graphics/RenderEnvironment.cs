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
}
