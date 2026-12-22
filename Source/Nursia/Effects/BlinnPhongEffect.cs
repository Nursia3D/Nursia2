using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Default effect that renders with Blinn-Phong lighting.
/// </summary>
public sealed class BlinnPhongEffect : BaseEffect
{
	private readonly EffectParameter _worldParam;
	private readonly EffectParameter _worldViewProjectionParam;
	private readonly EffectParameter _cameraPositionParam;
	private readonly EffectParameter _diffuseColorParam;
	private readonly EffectParameter _specularColorParam;
	private readonly EffectParameter _specularPowerParam;
	private readonly EffectParameter _lightDirectionParam;
	private readonly EffectParameter _lightColorParam;
	private readonly EffectParameter _ambientLightColorParam;
	private readonly EffectParameter _useLightingParam;

	private bool _isDirty = true;
	private Vector3 _lightDirection = Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f));
	private Vector3 _lightColor = Vector3.One;
	private Vector3 _ambientLightColor = new(0.35f);
	private Vector4 _diffuseColor = Vector4.One;
	private Vector4 _specularColor = new(0.04f, 0.04f, 0.04f, 1f);
	private float _specularPower = 32f;
	private bool _useLighting = true;

	/// <summary>
	/// Initializes a new instance of the <see cref="BlinnPhongEffect"/> class.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Nrs.Game"/> has not been set.
	/// </exception>
	public BlinnPhongEffect()
		: base(LoadEffect())
	{
		_worldParam = GetParameter("World");
		_worldViewProjectionParam = GetParameter("WorldViewProjection");
		_cameraPositionParam = GetParameter("CameraPosition");
		_diffuseColorParam = GetParameter("DiffuseColor");
		_specularColorParam = GetParameter("SpecularColor");
		_specularPowerParam = GetParameter("SpecularPower");
		_lightDirectionParam = GetParameter("LightDirection");
		_lightColorParam = GetParameter("LightColor");
		_ambientLightColorParam = GetParameter("AmbientLightColor");
		_useLightingParam = GetParameter("UseLighting");
	}

	/// <summary>
	/// Gets or sets the diffuse color of the rendered geometry.
	/// </summary>
	public Vector4 DiffuseColor
	{
		get => _diffuseColor;
		set
		{
			if (_diffuseColor == value)
			{
				return;
			}

			_diffuseColor = value;
			_isDirty = true;
		}
	}

	/// <summary>
	/// Gets or sets the specular color of the rendered geometry.
	/// </summary>
	public Vector4 SpecularColor
	{
		get => _specularColor;
		set
		{
			if (_specularColor == value)
			{
				return;
			}

			_specularColor = value;
			_isDirty = true;
		}
	}

	/// <summary>
	/// Gets or sets the Blinn-Phong specular power.
	/// </summary>
	public float SpecularPower
	{
		get => _specularPower;
		set
		{
			if (_specularPower == value)
			{
				return;
			}

			_specularPower = value;
			_isDirty = true;
		}
	}

	/// <summary>
	/// Gets or sets whether lighting is enabled.
	/// </summary>
	public bool UseLighting
	{
		get => _useLighting;
		set
		{
			if (_useLighting == value)
			{
				return;
			}

			_useLighting = value;
			_isDirty = true;
		}
	}

	/// <summary>
	/// Gets or sets the direction the directional light travels.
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

			Vector3 direction = Vector3.Normalize(value);
			if (_lightDirection == direction)
			{
				return;
			}

			_lightDirection = direction;
			_isDirty = true;
		}
	}

	/// <summary>
	/// Gets or sets the diffuse color of the directional light.
	/// </summary>
	public Vector3 LightColor
	{
		get => _lightColor;
		set
		{
			if (_lightColor == value)
			{
				return;
			}

			_lightColor = value;
			_isDirty = true;
		}
	}

	/// <summary>
	/// Gets or sets the color of ambient lighting.
	/// </summary>
	public Vector3 AmbientLightColor
	{
		get => _ambientLightColor;
		set
		{
			if (_ambientLightColor == value)
			{
				return;
			}

			_ambientLightColor = value;
			_isDirty = true;
		}
	}

	/// <inheritdoc/>
	protected override void OnApply()
	{
		base.OnApply();

		if (!_isDirty)
		{
			return;
		}

		_isDirty = false;

		_diffuseColorParam.SetValue(_diffuseColor);
		_specularColorParam.SetValue(_specularColor);
		_specularPowerParam.SetValue(_specularPower);
		_useLightingParam.SetValue(_useLighting ? 1f : 0f);
		_lightDirectionParam.SetValue(_lightDirection);
		_lightColorParam.SetValue(_lightColor);
		_ambientLightColorParam.SetValue(_ambientLightColor);
	}

	/// <inheritdoc/>
	protected override void ApplyTransformParameters()
	{
		_worldParam.SetValue(World);
		_worldViewProjectionParam.SetValue(World * Camera.View * Camera.Projection);
		_cameraPositionParam.SetValue(Camera.Position);
	}

	private static Effect LoadEffect()
	{
		return EffectsAssets.LoadEffect("BlinnPhong.efb");
	}
}
