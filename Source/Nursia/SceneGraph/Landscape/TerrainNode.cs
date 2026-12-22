using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.Graphics;

namespace Nursia.SceneGraph.Landscape;

/// <summary>
/// A scene node that renders a height field as a grid of terrain patches.
/// </summary>
public sealed class TerrainNode : SceneNode, IDisposable
{
	/// <summary>
	/// The default patch size in height field cells.
	/// </summary>
	public const int DefaultPatchSize = 32;

	/// <summary>
	/// The default number of detail levels generated per patch.
	/// </summary>
	public const int DefaultDetailLevels = 3;

	/// <summary>
	/// The default vertical skirt scale relative to the terrain height.
	/// </summary>
	public const float DefaultSkirtScale = 0.1f;

	private static readonly Vector4[] LodTintColors = new[]
	{
		new Vector4(1f, 0.2f, 0.85f, 0.55f),
		new Vector4(0.1f, 0.85f, 1f, 0.55f),
		new Vector4(1f, 0.9f, 0.15f, 0.55f),
		new Vector4(1f, 0.3f, 0.1f, 0.55f),
		new Vector4(0.2f, 1f, 0.35f, 0.55f)
	};

	private readonly HeightField _heightField;
	private readonly Vector3 _scale;
	private readonly int _patchSize;
	private readonly int _detailLevels;
	private readonly float _skirtScale;
	private readonly List<TerrainPatch> _patches = [];
	private TerrainEffect? _effect;
	private TerrainEffect?[]? _lodEffects;
	private bool _ownsEffect;
	private bool _disposed;

	/// <summary>
	/// Initializes a new instance of the <see cref="TerrainNode"/> class with default settings.
	/// </summary>
	/// <param name="heightField">The height field that defines the terrain shape.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="heightField"/> is <see langword="null"/>.
	/// </exception>
	public TerrainNode(HeightField heightField)
		: this(heightField, Vector3.One)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="TerrainNode"/> class.
	/// </summary>
	/// <param name="heightField">The height field that defines the terrain shape.</param>
	/// <param name="scale">The local scale applied to the terrain geometry.</param>
	/// <param name="patchSize">The patch size in height field cells.</param>
	/// <param name="detailLevels">The number of detail levels generated for each patch.</param>
	/// <param name="skirtScale">The vertical skirt scale relative to the terrain height.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="heightField"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="patchSize"/> is less than 1, <paramref name="detailLevels"/> is outside
	/// the range 1..16, or <paramref name="skirtScale"/> is invalid.
	/// </exception>
	public TerrainNode(
		HeightField heightField,
		Vector3 scale,
		int patchSize = DefaultPatchSize,
		int detailLevels = DefaultDetailLevels,
		float skirtScale = DefaultSkirtScale)
	{
		ArgumentNullException.ThrowIfNull(heightField);

		if (patchSize < 1)
		{
			throw new ArgumentOutOfRangeException(nameof(patchSize), patchSize, "Patch size must be at least 1.");
		}

		if (detailLevels < 1 || detailLevels > 16)
		{
			throw new ArgumentOutOfRangeException(nameof(detailLevels), detailLevels, "Detail levels must be in the range 1..16.");
		}

		if (!float.IsFinite(skirtScale) || skirtScale < 0f)
		{
			throw new ArgumentOutOfRangeException(nameof(skirtScale), skirtScale, "Skirt scale must be a finite, non-negative number.");
		}

		_heightField = heightField;
		_scale = scale;
		_patchSize = patchSize;
		_detailLevels = detailLevels;
		_skirtScale = skirtScale;

		int row = 0;
		for (int z = 0; z < heightField.Rows - 1; z += patchSize, ++row)
		{
			int z1 = z;
			int z2 = Math.Min(z1 + patchSize, heightField.Rows - 1);
			int column = 0;

			for (int x = 0; x < heightField.Columns - 1; x += patchSize, ++column)
			{
				int x1 = x;
				int x2 = Math.Min(x1 + patchSize, heightField.Columns - 1);
				var patch = new TerrainPatch(
					this,
					_patches.Count,
					row,
					column,
					x1,
					z1,
					x2,
					z2);
				_patches.Add(patch);
			}
		}

		Vector3 min = new(float.PositiveInfinity);
		Vector3 max = new(float.NegativeInfinity);
		foreach (TerrainPatch patch in _patches)
		{
			min = Vector3.Min(min, patch.Bounds.Min);
			max = Vector3.Max(max, patch.Bounds.Max);
		}

		Bounds = new BoundingBox(min, max);
		Flags = SceneNodeFlags.Renderable;
	}

	/// <summary>
	/// Gets the height field that defines the terrain.
	/// </summary>
	public HeightField HeightField => _heightField;

	/// <summary>
	/// Gets the local scale applied to the terrain geometry.
	/// </summary>
	public Vector3 Scale => _scale;

	/// <summary>
	/// Gets the patch size in height field cells.
	/// </summary>
	public int PatchSize => _patchSize;

	/// <summary>
	/// Gets the number of generated detail levels per patch.
	/// </summary>
	public int DetailLevels => _detailLevels;

	/// <summary>
	/// Gets the vertical skirt scale relative to the terrain height.
	/// </summary>
	public float SkirtScale => _skirtScale;

	/// <summary>
	/// Gets the terrain patches.
	/// </summary>
	public IReadOnlyList<TerrainPatch> Patches => _patches;

	/// <summary>
	/// Gets the local bounding box of the terrain surface, excluding skirts.
	/// </summary>
	public BoundingBox Bounds { get; }

	/// <summary>
	/// Gets or sets the splat texture whose RGBA channels determine the weights of the paint
	/// layers.
	/// </summary>
	public Texture2D? SplatTexture { get; set; }

	/// <summary>
	/// Gets the texture layers blended across the terrain. Up to
	/// <see cref="TerrainEffect.MaxLayers"/> layers are supported.
	/// </summary>
	public IList<TerrainLayer> Layers { get; } = new List<TerrainLayer>();

	/// <summary>
	/// Gets or sets the effect used to render the terrain. A new
	/// <see cref="TerrainEffect"/> is created on first access when no effect is assigned.
	/// </summary>
	/// <exception cref="ArgumentNullException">
	/// The assigned value is <see langword="null"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Nrs.Game"/> has not been set when creating the default effect.
	/// </exception>
	public TerrainEffect Effect
	{
		get
		{
			if (_effect is null)
			{
				_effect = new TerrainEffect();
				_ownsEffect = true;
			}

			return _effect;
		}
		set
		{
			ArgumentNullException.ThrowIfNull(value);
			_effect = value;
			_ownsEffect = false;
		}
	}

	/// <summary>
	/// Generates every patch's LOD mesh parts. This is called automatically on the first
	/// render if it has not been called explicitly.
	/// </summary>
	/// <exception cref="ObjectDisposedException">
	/// The terrain has been disposed.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// A patch has already generated its LOD levels.
	/// </exception>
	public void GenerateLods()
	{
		ObjectDisposedException.ThrowIf(_disposed, this);

		foreach (TerrainPatch patch in _patches)
		{
			patch.GenerateLods();
		}
	}

	/// <summary>
	/// Gets the world-space height of the terrain at the specified X and Z coordinates.
	/// </summary>
	/// <param name="x">The world-space X coordinate.</param>
	/// <param name="z">The world-space Z coordinate.</param>
	/// <returns>
	/// The interpolated world-space height, clamped to the terrain boundaries.
	/// </returns>
	public float GetHeight(float x, float z)
	{
		Matrix inverseWorld = Matrix.Invert(GlobalTransform);
		Vector3 local = Vector3.Transform(new Vector3(x, 0f, z), inverseWorld);
		float column = local.X / _scale.X + (_heightField.Columns - 1) * 0.5f;
		float row = local.Z / _scale.Z + (_heightField.Rows - 1) * 0.5f;
		float height = _heightField.GetHeight(column, row) * _scale.Y;

		if (GlobalTransform.Decompose(out Vector3 worldScale, out _, out _))
		{
			height *= worldScale.Y;
		}

		return height;
	}

	/// <inheritdoc/>
	/// <exception cref="InvalidOperationException">
	/// The terrain has more than <see cref="TerrainEffect.MaxLayers"/> layers.
	/// </exception>
	public override void Render(Renderer renderer)
	{
		ArgumentNullException.ThrowIfNull(renderer);
		ObjectDisposedException.ThrowIf(_disposed, this);

		if (Layers.Count > TerrainEffect.MaxLayers)
		{
			throw new InvalidOperationException(
				$"Terrain supports at most {TerrainEffect.MaxLayers} layers.");
		}

		if (_patches.Count > 0 && _patches[0].Lods.Count == 0)
		{
			GenerateLods();
		}

		TerrainEffect effect = Effect;
		ApplyLayers(effect);

		Camera? camera = renderer.Camera;
		Matrix world = GlobalTransform;
		bool showLods = Nrs.Debug.ShowTerrainLods;

		if (!showLods)
		{
			effect.DebugTint = Vector4.Zero;
		}

		foreach (TerrainPatch patch in _patches)
		{
			int level = camera is null ? 0 : patch.SelectLod(camera, world);
			TerrainEffect patchEffect = showLods
				? GetLodEffect(level % LodTintColors.Length)
				: effect;

			renderer.EnqueuePart(patch.GetMeshPart(level), world, patchEffect);
		}

		base.Render(renderer);
	}

	/// <summary>
	/// Releases the GPU resources used by the terrain and its default effect.
	/// </summary>
	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;

		foreach (TerrainPatch patch in _patches)
		{
			patch.Dispose();
		}

		if (_ownsEffect)
		{
			_effect?.Dispose();
		}

		if (_lodEffects is not null)
		{
			foreach (TerrainEffect? lodEffect in _lodEffects)
			{
				lodEffect?.Dispose();
			}
		}

		_lodEffects = null;
		_effect = null;
	}

	private TerrainEffect GetLodEffect(int tintIndex)
	{
		_lodEffects ??= new TerrainEffect?[LodTintColors.Length];

		TerrainEffect? effect = _lodEffects[tintIndex];
		if (effect is null)
		{
			effect = new TerrainEffect
			{
				DebugTint = LodTintColors[tintIndex]
			};
			_lodEffects[tintIndex] = effect;
		}

		ApplyLayers(effect);
		return effect;
	}

	private void ApplyLayers(TerrainEffect effect)
	{
		effect.SplatTexture = SplatTexture;

		for (int i = 0; i < TerrainEffect.MaxLayers; ++i)
		{
			if (i < Layers.Count)
			{
				TerrainLayer layer = Layers[i]
					?? throw new InvalidOperationException("Terrain layers cannot be null.");
				effect.SetLayer(i, layer.Texture, layer.Repeat, layer.BlendMask, layer.Tint);
			}
			else
			{
				Vector4 blendMask = i == 0 && Layers.Count == 0
					? new Vector4(1f, 0f, 0f, 0f)
					: Vector4.Zero;
				effect.SetLayer(i, null, Vector2.One, blendMask, Vector4.One);
			}
		}
	}
}
