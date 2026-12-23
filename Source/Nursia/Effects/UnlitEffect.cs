using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Effect that renders meshes without lighting.
/// </summary>
public sealed class UnlitEffect : BaseEffect
{
	[Flags]
	private enum DirtyFlags
	{
		None = 0,
		WorldViewProjection = 1 << 0,
		MaterialColor = 1 << 1,
		Fog = 1 << 2,
		FogColor = 1 << 3,
		FogEnable = 1 << 4,
		DiffuseTexture = 1 << 5,
		Skinning = 1 << 6,
		All = WorldViewProjection | MaterialColor | Fog | FogColor | FogEnable | DiffuseTexture | Skinning
	}

	private readonly EffectParameter? _worldParam;
	private readonly EffectParameter? _worldViewProjectionParam;
	private readonly EffectParameter? _viewProjectionParam;
	private readonly EffectParameter _diffuseTextureParam;
	private readonly EffectParameter _diffuseColorParam;
	private readonly EffectParameter _fogVectorParam;
	private readonly EffectParameter _fogColorParam;
	private readonly EffectParameter? _bonesParam;

	private Matrix _world = Matrix.Identity;
	private Matrix _view = Matrix.Identity;
	private Matrix _projection = Matrix.Identity;
	private Texture2D? _diffuseTexture;
	private Matrix[]? _skinTransforms;
	private Vector4 _diffuseColor = Vector4.One;
	private bool _fogEnabled;
	private float _fogStart;
	private float _fogEnd = 1f;
	private Vector3 _fogColor;
	private DirtyFlags dirtyFlags = DirtyFlags.All;

	/// <summary>
	/// Initializes a new instance of the <see cref="UnlitEffect"/> class.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Nrs.Game"/> has not been set.
	/// </exception>
	public UnlitEffect()
		: this(EffectVariant.Default)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="UnlitEffect"/> class.
	/// </summary>
	/// <param name="variant">The shader variant to load.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="variant"/> is not a valid <see cref="EffectVariant"/> value.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Nrs.Game"/> has not been set.
	/// </exception>
	public UnlitEffect(EffectVariant variant)
		: base(LoadEffect(variant))
	{
		Variant = variant;
		_worldParam = Variant == EffectVariant.Instanced ? GetParameter("World") : null;
		_worldViewProjectionParam = Variant == EffectVariant.Instanced ? null : GetParameter("WorldViewProjection");
		_viewProjectionParam = Variant == EffectVariant.Instanced ? GetParameter("ViewProjection") : null;
		_diffuseTextureParam = GetParameter("DiffuseTexture");
		_diffuseColorParam = GetParameter("DiffuseColor");
		_fogVectorParam = GetParameter("FogVector");
		_fogColorParam = GetParameter("FogColor");
		_bonesParam = Variant == EffectVariant.Skinned ? GetParameter("Bones") : null;
	}

	/// <summary>
	/// Gets or sets the bone transforms used to skin the mesh.
	/// </summary>
	public Matrix[]? SkinTransforms
	{
		get => _skinTransforms;
		set
		{
			if (value is not null && Variant != EffectVariant.Skinned)
			{
				throw new InvalidOperationException(
					"Skin transforms can only be assigned to an effect created with skinned: true.");
			}

			if (value is not null && value.Length > Nrs.Constants.MaximumBones)
			{
				throw new ArgumentOutOfRangeException(
					nameof(value),
					value.Length,
					$"At most {Nrs.Constants.MaximumBones} bone transforms are supported.");
			}

			_skinTransforms = value;
			dirtyFlags |= DirtyFlags.Skinning;
		}
	}

	/// <inheritdoc/>
	public Matrix World
	{
		get => _world;
		set
		{
			_world = value;
			dirtyFlags |= DirtyFlags.WorldViewProjection | DirtyFlags.Fog;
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
	public override void SetEffectParameters(EffectParameters parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);

		View = parameters.View;
		Projection = parameters.Projection;
		FogEnabled = parameters.FogEnabled;
		FogStart = parameters.FogStart;
		FogEnd = parameters.FogEnd;
		FogColor = parameters.FogColor;
	}

	/// <inheritdoc/>
	public override void SetInstanceParameters(InstanceParameters parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);

		World = parameters.World;
		SkinTransforms = parameters.SkinTransforms;
	}

	/// <inheritdoc/>
	protected override void OnApply()
	{
		base.OnApply();

		if ((dirtyFlags & DirtyFlags.WorldViewProjection) != 0)
		{
			if (Variant == EffectVariant.Instanced)
			{
				_worldParam!.SetValue(_world);
				_viewProjectionParam!.SetValue(_view * _projection);
			}
			else
			{
				_worldViewProjectionParam!.SetValue(_world * _view * _projection);
			}

			dirtyFlags &= ~DirtyFlags.WorldViewProjection;
		}

		if ((dirtyFlags & DirtyFlags.MaterialColor) != 0)
		{
			_diffuseColorParam.SetValue(_diffuseColor);
			dirtyFlags &= ~DirtyFlags.MaterialColor;
		}

		if ((dirtyFlags & DirtyFlags.DiffuseTexture) != 0)
		{
			_diffuseTextureParam.SetValue(_diffuseTexture ?? Resources.WhiteTexture);
			dirtyFlags &= ~DirtyFlags.DiffuseTexture;
		}

		if ((dirtyFlags & DirtyFlags.Skinning) != 0)
		{
			if (_bonesParam is not null && _skinTransforms is { Length: > 0 })
			{
				_bonesParam.SetValue(_skinTransforms);
			}

			dirtyFlags &= ~DirtyFlags.Skinning;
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
				SetFogVector(Variant == EffectVariant.Instanced ? _view : _world * _view);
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

	private static Effect LoadEffect(EffectVariant variant)
	{
		return EffectsAssets.LoadEffect("Unlit.efb", variant);
	}
}
