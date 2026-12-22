using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Effect that renders with Blinn-Phong lighting.
/// </summary>
public sealed class BlinnPhongEffect : BaseEffect, IEffectTransforms2, IEffectDirectLight, IEffectFog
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
		Fog = 1 << 5,
		FogColor = 1 << 6,
		FogEnable = 1 << 7,
		DiffuseTexture = 1 << 8,
		All = World | WorldViewProjection | CameraPosition | MaterialColor | Lighting | Fog | FogColor | FogEnable | DiffuseTexture
	}

	private readonly EffectParameter _worldParam;
	private readonly EffectParameter _worldViewProjectionParam;
	private readonly EffectParameter _cameraPositionParam;
	private readonly EffectParameter _diffuseTextureParam;
	private readonly EffectParameter _diffuseColorParam;
	private readonly EffectParameter _specularColorParam;
	private readonly EffectParameter _specularPowerParam;
	private readonly EffectParameter _lightDirectionParam;
	private readonly EffectParameter _lightColorParam;
	private readonly EffectParameter _ambientLightColorParam;
	private readonly EffectParameter _fogVectorParam;
	private readonly EffectParameter _fogColorParam;

	private Matrix _world = Matrix.Identity;
	private Matrix _view = Matrix.Identity;
	private Matrix _projection = Matrix.Identity;
	private Vector3 _cameraPosition;
	private Texture2D? _diffuseTexture;
	private Vector3 _lightDirection = Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f));
	private Vector3 _lightColor = Vector3.One;
	private Vector3 _ambientLightColor = new(0.35f);
	private Vector4 _diffuseColor = Vector4.One;
	private Vector4 _specularColor = new(0.04f, 0.04f, 0.04f, 1f);
	private float _specularPower = 32f;
	private bool _fogEnabled;
	private float _fogStart;
	private float _fogEnd = 1f;
	private Vector3 _fogColor;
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
		_diffuseTextureParam = GetParameter("DiffuseTexture");
		_diffuseColorParam = GetParameter("DiffuseColor");
		_specularColorParam = GetParameter("SpecularColor");
		_specularPowerParam = GetParameter("SpecularPower");
		_lightDirectionParam = GetParameter("LightDirection");
		_lightColorParam = GetParameter("LightColor");
		_ambientLightColorParam = GetParameter("AmbientLightColor");
		_fogVectorParam = GetParameter("FogVector");
		_fogColorParam = GetParameter("FogColor");
	}

	/// <inheritdoc/>
	public Matrix World
	{
		get => _world;
		set
		{
			_world = value;
			dirtyFlags |= DirtyFlags.World | DirtyFlags.WorldViewProjection | DirtyFlags.Fog;
		}
	}

	/// <inheritdoc/>
	public Matrix View
	{
		get => _view;
		set
		{
			_view = value;
			dirtyFlags |= DirtyFlags.WorldViewProjection | DirtyFlags.Fog;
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
	/// Gets or sets the diffuse texture of the rendered geometry. When <see langword="null"/>,
	/// a white texture is used.
	/// </summary>
	public Texture2D? DiffuseTexture
	{
		get => _diffuseTexture;
		set
		{
			_diffuseTexture = value;
			dirtyFlags |= DirtyFlags.DiffuseTexture;
		}
	}

	/// <summary>
	/// Gets or sets the diffuse color of the rendered geometry. It is multiplied with
	/// <see cref="DiffuseTexture"/>.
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
	public Vector3 FogColor
	{
		get => _fogColor;
		set
		{
			_fogColor = value;
			dirtyFlags |= DirtyFlags.FogColor;
		}
	}

	/// <inheritdoc/>
	public bool FogEnabled
	{
		get => _fogEnabled;
		set
		{
			if (_fogEnabled != value)
			{
				_fogEnabled = value;
				dirtyFlags |= DirtyFlags.FogEnable;
			}
		}
	}

	/// <inheritdoc/>
	public float FogEnd
	{
		get => _fogEnd;
		set
		{
			_fogEnd = value;
			dirtyFlags |= DirtyFlags.Fog;
		}
	}

	/// <inheritdoc/>
	public float FogStart
	{
		get => _fogStart;
		set
		{
			_fogStart = value;
			dirtyFlags |= DirtyFlags.Fog;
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

		if ((dirtyFlags & DirtyFlags.DiffuseTexture) != 0)
		{
			_diffuseTextureParam.SetValue(_diffuseTexture ?? Resources.WhiteTexture);
			dirtyFlags &= ~DirtyFlags.DiffuseTexture;
		}

		if ((dirtyFlags & DirtyFlags.Lighting) != 0)
		{
			_lightDirectionParam.SetValue(_lightDirection);
			_lightColorParam.SetValue(_lightColor);
			_ambientLightColorParam.SetValue(_ambientLightColor);
			dirtyFlags &= ~DirtyFlags.Lighting;
		}

		if ((dirtyFlags & DirtyFlags.FogColor) != 0)
		{
			_fogColorParam.SetValue(_fogColor);
			dirtyFlags &= ~DirtyFlags.FogColor;
		}

		if (_fogEnabled)
		{
			if ((dirtyFlags & (DirtyFlags.Fog | DirtyFlags.FogEnable)) != 0)
			{
				SetFogVector(_world * _view);
				dirtyFlags &= ~(DirtyFlags.Fog | DirtyFlags.FogEnable);
			}
		}
		else if ((dirtyFlags & DirtyFlags.FogEnable) != 0)
		{
			_fogVectorParam.SetValue(Vector4.Zero);
			dirtyFlags &= ~(DirtyFlags.Fog | DirtyFlags.FogEnable);
		}
	}

	private void SetFogVector(Matrix worldView)
	{
		if (_fogStart == _fogEnd)
		{
			_fogVectorParam.SetValue(new Vector4(0f, 0f, 0f, 1f));
			return;
		}

		float scale = 1f / (_fogStart - _fogEnd);
		var fogVector = new Vector4(
			worldView.M13 * scale,
			worldView.M23 * scale,
			worldView.M33 * scale,
			(worldView.M43 + _fogStart) * scale);
		_fogVectorParam.SetValue(fogVector);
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
