using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Effect that renders with Blinn-Phong lighting.
/// </summary>
public sealed class BlinnPhongEffect : Effect, IEffectTransforms2, IEffectDirectLight
{
	[Flags]
	private enum DirtyFlags
	{
		None = 0,
		World = 1 << 0,
		WorldViewProjection = 1 << 1,
		CameraPosition = 1 << 2,
		MaterialColor = 1 << 3,
		Lighting = 1 << 4,
		All = World | WorldViewProjection | CameraPosition | MaterialColor | Lighting
	}

	private readonly EffectParameter _worldParam;
	private readonly EffectParameter _worldViewProjectionParam;
	private readonly EffectParameter _cameraPositionParam;
	private readonly EffectParameter _diffuseColorParam;
	private readonly EffectParameter _specularColorParam;
	private readonly EffectParameter _specularPowerParam;
	private readonly EffectParameter _lightDirectionParam;
	private readonly EffectParameter _lightColorParam;
	private readonly EffectParameter _ambientLightColorParam;

	private Matrix _world = Matrix.Identity;
	private Matrix _view = Matrix.Identity;
	private Matrix _projection = Matrix.Identity;
	private Vector3 _cameraPosition;
	private Vector3 _lightDirection = Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f));
	private Vector3 _lightColor = Vector3.One;
	private Vector3 _ambientLightColor = new(0.35f);
	private Vector4 _diffuseColor = Vector4.One;
	private Vector4 _specularColor = new(0.04f, 0.04f, 0.04f, 1f);
	private float _specularPower = 32f;
	private DirtyFlags dirtyFlags = DirtyFlags.All;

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
	}

	/// <inheritdoc/>
	public Matrix World
	{
		get => _world;
		set
		{
			_world = value;
			dirtyFlags |= DirtyFlags.World | DirtyFlags.WorldViewProjection;
		}
	}

	/// <inheritdoc/>
	public Matrix View
	{
		get => _view;
		set
		{
			_view = value;
			dirtyFlags |= DirtyFlags.WorldViewProjection;
		}
	}

	/// <inheritdoc/>
	public Matrix Projection
	{
		get => _projection;
		set
		{
			_projection = value;
			dirtyFlags |= DirtyFlags.WorldViewProjection;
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

	/// <summary>
	/// Gets or sets the diffuse color of the rendered geometry.
	/// </summary>
	public Vector4 DiffuseColor
	{
		get => _diffuseColor;
		set
		{
			_diffuseColor = value;
			dirtyFlags |= DirtyFlags.MaterialColor;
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
			_specularColor = value;
			dirtyFlags |= DirtyFlags.MaterialColor;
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
			_specularPower = value;
			dirtyFlags |= DirtyFlags.MaterialColor;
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
	public Vector3 AmbientLightColor
	{
		get => _ambientLightColor;
		set
		{
			_ambientLightColor = value;
			dirtyFlags |= DirtyFlags.Lighting;
		}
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

		if ((dirtyFlags & DirtyFlags.WorldViewProjection) != 0)
		{
			_worldViewProjectionParam.SetValue(_world * _view * _projection);
			dirtyFlags &= ~DirtyFlags.WorldViewProjection;
		}

		if ((dirtyFlags & DirtyFlags.CameraPosition) != 0)
		{
			_cameraPositionParam.SetValue(_cameraPosition);
			dirtyFlags &= ~DirtyFlags.CameraPosition;
		}

		if ((dirtyFlags & DirtyFlags.MaterialColor) != 0)
		{
			_diffuseColorParam.SetValue(_diffuseColor);
			_specularColorParam.SetValue(_specularColor);
			_specularPowerParam.SetValue(_specularPower);
			dirtyFlags &= ~DirtyFlags.MaterialColor;
		}

		if ((dirtyFlags & DirtyFlags.Lighting) != 0)
		{
			_lightDirectionParam.SetValue(_lightDirection);
			_lightColorParam.SetValue(_lightColor);
			_ambientLightColorParam.SetValue(_ambientLightColor);
			dirtyFlags &= ~DirtyFlags.Lighting;
		}
	}

	private EffectParameter GetParameter(string name)
	{
		return Parameters[name]
			?? throw new InvalidOperationException($"Effect parameter '{name}' was not found.");
	}

	private static Effect LoadEffect()
	{
		return EffectsAssets.LoadEffect("BlinnPhong.efb");
	}
}
