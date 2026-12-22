using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Effect that renders lit, fogged terrain with blended texture layers.
/// </summary>
public sealed class TerrainEffect : Effect, IEffectTransforms, IEffectDirectLight, IEffectFog
{
	[Flags]
	private enum DirtyFlags
	{
		None = 0,
		World = 1 << 0,
		WorldViewProjection = 1 << 1,
		Lighting = 1 << 2,
		Fog = 1 << 3,
		FogColor = 1 << 4,
		FogEnable = 1 << 5,
		Layers = 1 << 6,
		All = World | WorldViewProjection | Lighting | Fog | FogColor | FogEnable | Layers
	}

	/// <summary>
	/// The maximum number of texture layers supported by the terrain effect.
	/// </summary>
	public const int MaxLayers = 3;

	private readonly EffectParameter _worldParam;
	private readonly EffectParameter _worldViewProjectionParam;
	private readonly EffectParameter _lightDirectionParam;
	private readonly EffectParameter _lightColorParam;
	private readonly EffectParameter _ambientLightColorParam;
	private readonly EffectParameter _fogVectorParam;
	private readonly EffectParameter _fogColorParam;
	private readonly EffectParameter[] _layerTextureParams;
	private readonly EffectParameter[] _layerRepeatParams;
	private readonly EffectParameter[] _layerBlendTextureParams;
	private readonly EffectParameter[] _layerBlendMaskParams;

	private Matrix _world = Matrix.Identity;
	private Matrix _view = Matrix.Identity;
	private Matrix _projection = Matrix.Identity;
	private Vector3 _lightDirection = Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f));
	private Vector3 _lightColor = Vector3.One;
	private Vector3 _ambientLightColor = new(0.35f);
	private bool _fogEnabled;
	private float _fogStart;
	private float _fogEnd = 1f;
	private Vector3 _fogColor;
	private readonly Texture2D?[] _layerTextures = new Texture2D?[MaxLayers];
	private readonly Vector2[] _layerRepeats = new[] { Vector2.One, Vector2.One, Vector2.One };
	private readonly Texture2D?[] _layerBlendTextures = new Texture2D?[MaxLayers];
	private readonly Vector4[] _layerBlendMasks = new Vector4[MaxLayers];
	private DirtyFlags dirtyFlags = DirtyFlags.All;

	/// <summary>
	/// Initializes a new instance of the <see cref="TerrainEffect"/> class.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Nrs.Game"/> has not been set.
	/// </exception>
	public TerrainEffect()
		: base(LoadEffect())
	{
		_worldParam = GetParameter("World");
		_worldViewProjectionParam = GetParameter("WorldViewProjection");
		_lightDirectionParam = GetParameter("LightDirection");
		_lightColorParam = GetParameter("LightColor");
		_ambientLightColorParam = GetParameter("AmbientLightColor");
		_fogVectorParam = GetParameter("FogVector");
		_fogColorParam = GetParameter("FogColor");

		_layerTextureParams = new[]
		{
			GetParameter("Layer0Texture"),
			GetParameter("Layer1Texture"),
			GetParameter("Layer2Texture")
		};
		_layerRepeatParams = new[]
		{
			GetParameter("Layer0Repeat"),
			GetParameter("Layer1Repeat"),
			GetParameter("Layer2Repeat")
		};
		_layerBlendTextureParams = new[]
		{
			GetParameter("Layer1BlendTexture"),
			GetParameter("Layer2BlendTexture")
		};
		_layerBlendMaskParams = new[]
		{
			GetParameter("Layer1BlendMask"),
			GetParameter("Layer2BlendMask")
		};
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

	/// <summary>
	/// Sets the texture layer at the specified index.
	/// </summary>
	/// <param name="index">The layer index from 0 to <see cref="MaxLayers"/> - 1.</param>
	/// <param name="texture">
	/// The diffuse texture of the layer, or <see langword="null"/> to use a white texture.
	/// </param>
	/// <param name="repeat">The texture repeat count across the terrain.</param>
	/// <param name="blendTexture">
	/// The blend map texture, or <see langword="null"/> for no blending.
	/// </param>
	/// <param name="blendChannel">
	/// The blend map channel: 0 = red, 1 = green, 2 = blue, 3 = alpha.
	/// </param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="index"/> is outside the supported layer range, or
	/// <paramref name="blendChannel"/> is outside 0 to 3.
	/// </exception>
	public void SetLayer(
		int index,
		Texture2D? texture,
		Vector2 repeat,
		Texture2D? blendTexture = null,
		int blendChannel = 0)
	{
		if (index < 0 || index >= MaxLayers)
		{
			throw new ArgumentOutOfRangeException(nameof(index));
		}

		if (blendChannel < 0 || blendChannel > 3)
		{
			throw new ArgumentOutOfRangeException(nameof(blendChannel));
		}

		Vector4 blendMask = blendTexture is null ? Vector4.Zero : CreateBlendMask(blendChannel);
		if (_layerTextures[index] == texture
			&& _layerRepeats[index] == repeat
			&& _layerBlendTextures[index] == blendTexture
			&& _layerBlendMasks[index] == blendMask)
		{
			return;
		}

		_layerTextures[index] = texture;
		_layerRepeats[index] = repeat;
		_layerBlendTextures[index] = blendTexture;
		_layerBlendMasks[index] = blendMask;
		dirtyFlags |= DirtyFlags.Layers;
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

		if ((dirtyFlags & DirtyFlags.Layers) != 0)
		{
			for (int i = 0; i < MaxLayers; ++i)
			{
				_layerTextureParams[i].SetValue(_layerTextures[i] ?? Resources.WhiteTexture);
				_layerRepeatParams[i].SetValue(_layerRepeats[i]);
			}

			for (int i = 1; i < MaxLayers; ++i)
			{
				_layerBlendTextureParams[i - 1].SetValue(
					_layerBlendTextures[i] ?? Resources.WhiteTexture);
				_layerBlendMaskParams[i - 1].SetValue(_layerBlendMasks[i]);
			}

			dirtyFlags &= ~DirtyFlags.Layers;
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

	private static Vector4 CreateBlendMask(int channel)
	{
		return channel switch
		{
			0 => new Vector4(1f, 0f, 0f, 0f),
			1 => new Vector4(0f, 1f, 0f, 0f),
			2 => new Vector4(0f, 0f, 1f, 0f),
			3 => new Vector4(0f, 0f, 0f, 1f),
			_ => Vector4.Zero
		};
	}

	private EffectParameter GetParameter(string name)
	{
		return Parameters[name]
			?? throw new InvalidOperationException($"Effect parameter '{name}' was not found.");
	}

	private static Effect LoadEffect()
	{
		return EffectsAssets.LoadEffect("Terrain.efb");
	}
}
