using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Effect that renders meshes without lighting.
/// </summary>
public sealed class UnlitEffect : BaseEffect, IEffectTransforms, IEffectFog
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
		All = WorldViewProjection | MaterialColor | Fog | FogColor | FogEnable | DiffuseTexture
	}

	private readonly EffectParameter _worldViewProjectionParam;
	private readonly EffectParameter _diffuseTextureParam;
	private readonly EffectParameter _diffuseColorParam;
	private readonly EffectParameter _fogVectorParam;
	private readonly EffectParameter _fogColorParam;

	private Matrix _world = Matrix.Identity;
	private Matrix _view = Matrix.Identity;
	private Matrix _projection = Matrix.Identity;
	private Texture2D? _diffuseTexture;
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
		: base(LoadEffect())
	{
		_worldViewProjectionParam = GetParameter("WorldViewProjection");
		_diffuseTextureParam = GetParameter("DiffuseTexture");
		_diffuseColorParam = GetParameter("DiffuseColor");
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
	protected override void OnApply()
	{
		base.OnApply();

		if ((dirtyFlags & DirtyFlags.WorldViewProjection) != 0)
		{
			_worldViewProjectionParam.SetValue(_world * _view * _projection);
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
		return EffectsAssets.LoadEffect("Unlit.efb");
	}
}
