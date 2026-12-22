using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Effect that renders meshes without lighting.
/// </summary>
public sealed class UnlitEffect : Effect, IEffectTransforms
{
	[Flags]
	private enum DirtyFlags
	{
		None = 0,
		WorldViewProjection = 1 << 0,
		MaterialColor = 1 << 1,
		All = WorldViewProjection | MaterialColor
	}

	private readonly EffectParameter _worldViewProjectionParam;
	private readonly EffectParameter _diffuseColorParam;

	private Matrix _world = Matrix.Identity;
	private Matrix _view = Matrix.Identity;
	private Matrix _projection = Matrix.Identity;
	private Vector4 _diffuseColor = Vector4.One;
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
		_diffuseColorParam = GetParameter("DiffuseColor");
	}

	/// <inheritdoc/>
	public Matrix World
	{
		get => _world;
		set
		{
			_world = value;
			dirtyFlags |= DirtyFlags.WorldViewProjection;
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
