using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Effect that renders lit, fogged terrain with blended texture layers.
/// </summary>
public sealed class TerrainEffect : BaseEffect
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
		SplatTexture = 1 << 7,
		DebugTint = 1 << 8,
		All = World | WorldViewProjection | Lighting | Fog | FogColor | FogEnable | Layers | SplatTexture | DebugTint
	}

	/// <summary>
	/// The maximum number of paint texture layers supported by the terrain effect.
	/// </summary>
	public const int MaxLayers = 4;

	private readonly EffectParameter _worldParam;
	private readonly EffectParameter _worldViewProjectionParam;
	private readonly EffectParameter _lightDirectionParam;
	private readonly EffectParameter _lightColorParam;
	private readonly EffectParameter _ambientLightColorParam;
	private readonly EffectParameter _fogVectorParam;
	private readonly EffectParameter _fogColorParam;
	private readonly EffectParameter _debugTintParam;
	private readonly EffectParameter _splatTextureParam;
	private readonly EffectParameter[] _paintTextureParams;
	private readonly EffectParameter[] _repeatParams;
	private readonly EffectParameter[] _blendMaskParams;
	private readonly EffectParameter[] _tintParams;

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
	private Vector4 _debugTint;
	private Texture2D? _splatTexture;
	private readonly Texture2D?[] _paintTextures = new Texture2D?[MaxLayers];
	private readonly Vector2[] _repeats = new[] { Vector2.One, Vector2.One, Vector2.One, Vector2.One };
	private readonly Vector4[] _blendMasks = new[]
	{
		new Vector4(1f, 0f, 0f, 0f),
		Vector4.Zero,
		Vector4.Zero,
		Vector4.Zero
	};
	private readonly Vector4[] _tints = new[] { Vector4.One, Vector4.One, Vector4.One, Vector4.One };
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
		_debugTintParam = GetParameter("DebugTint");
		_splatTextureParam = GetParameter("SplatTexture");

		_paintTextureParams = new[]
		{
			GetParameter("PaintTexture0"),
			GetParameter("PaintTexture1"),
			GetParameter("PaintTexture2"),
			GetParameter("PaintTexture3")
		};
		_repeatParams = new[]
		{
			GetParameter("Repeat0"),
			GetParameter("Repeat1"),
			GetParameter("Repeat2"),
			GetParameter("Repeat3")
		};
		_blendMaskParams = new[]
		{
			GetParameter("BlendMask0"),
			GetParameter("BlendMask1"),
			GetParameter("BlendMask2"),
			GetParameter("BlendMask3")
		};
		_tintParams = new[]
		{
			GetParameter("Tint0"),
			GetParameter("Tint1"),
			GetParameter("Tint2"),
			GetParameter("Tint3")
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
	/// Gets or sets the splat texture whose RGBA channels determine the paint layer weights.
	/// When <see langword="null"/>, a white texture is used.
	/// </summary>
	public Texture2D? SplatTexture
	{
		get => _splatTexture;
		set
		{
			if (ReferenceEquals(_splatTexture, value))
			{
				return;
			}

			_splatTexture = value;
			dirtyFlags |= DirtyFlags.SplatTexture;
		}
	}

	/// <summary>
	/// Sets the paint layer at the specified index.
	/// </summary>
	/// <param name="index">The layer index from 0 to <see cref="MaxLayers"/> - 1.</param>
	/// <param name="texture">
	/// The paint texture of the layer, or <see langword="null"/> to use a white texture.
	/// </param>
	/// <param name="repeat">The texture repeat count across the terrain.</param>
	/// <param name="blendMask">
	/// The blend mask dotted with the splat texture RGBA channels to produce the layer weight.
	/// </param>
	/// <param name="tint">The color tint multiplied with the paint texture.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="index"/> is outside the supported layer range.
	/// </exception>
	public void SetLayer(
		int index,
		Texture2D? texture,
		Vector2 repeat,
		Vector4 blendMask,
		Vector4 tint)
	{
		if (index < 0 || index >= MaxLayers)
		{
			throw new ArgumentOutOfRangeException(nameof(index));
		}

		if (_paintTextures[index] == texture
			&& _repeats[index] == repeat
			&& _blendMasks[index] == blendMask
			&& _tints[index] == tint)
		{
			return;
		}

		_paintTextures[index] = texture;
		_repeats[index] = repeat;
		_blendMasks[index] = blendMask;
		_tints[index] = tint;
		dirtyFlags |= DirtyFlags.Layers;
	}

	internal Vector4 DebugTint
	{
		get => _debugTint;
		set
		{
			if (_debugTint == value)
			{
				return;
			}

			_debugTint = value;
			dirtyFlags |= DirtyFlags.DebugTint;
		}
	}

	/// <inheritdoc/>
	public override void SetEffectParameters(EffectParameters parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);

		View = parameters.View;
		Projection = parameters.Projection;
		LightDirection = parameters.LightDirection;
		LightColor = parameters.LightColor;
		AmbientLightColor = parameters.AmbientLightColor;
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
	}

	/// <inheritdoc/>
	protected override void OnApply()
	{
		base.OnApply();

		if ((dirtyFlags & DirtyFlags.DebugTint) != 0)
		{
			_debugTintParam.SetValue(_debugTint);
			dirtyFlags &= ~DirtyFlags.DebugTint;
		}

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

		if ((dirtyFlags & DirtyFlags.SplatTexture) != 0)
		{
			_splatTextureParam.SetValue(_splatTexture ?? Resources.WhiteTexture);
			dirtyFlags &= ~DirtyFlags.SplatTexture;
		}

		if ((dirtyFlags & DirtyFlags.Layers) != 0)
		{
			for (int i = 0; i < MaxLayers; ++i)
			{
				_paintTextureParams[i].SetValue(_paintTextures[i] ?? Resources.WhiteTexture);
				_repeatParams[i].SetValue(_repeats[i]);
				_blendMaskParams[i].SetValue(_blendMasks[i]);
				_tintParams[i].SetValue(_tints[i]);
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
