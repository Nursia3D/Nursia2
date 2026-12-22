using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Writes projected depth for the opaque scene into the red channel of a render target.
/// </summary>
internal sealed class DepthEffect : BaseEffect, IEffectTransforms
{
	[Flags]
	private enum DirtyFlags
	{
		None = 0,
		World = 1 << 0,
		ViewProjection = 1 << 1,
		All = World | ViewProjection
	}

	private readonly EffectParameter _worldParam;
	private readonly EffectParameter _viewProjectionParam;

	private Matrix _world = Matrix.Identity;
	private Matrix _view = Matrix.Identity;
	private Matrix _projection = Matrix.Identity;
	private DirtyFlags dirtyFlags = DirtyFlags.All;

	public DepthEffect()
		: base(LoadEffect())
	{
		_worldParam = GetParameter("World");
		_viewProjectionParam = GetParameter("ViewProjection");
	}

	/// <inheritdoc/>
	public Matrix World
	{
		get => _world;
		set
		{
			_world = value;
			dirtyFlags |= DirtyFlags.World;
		}
	}

	/// <inheritdoc/>
	public Matrix View
	{
		get => _view;
		set
		{
			_view = value;
			dirtyFlags |= DirtyFlags.ViewProjection;
		}
	}

	/// <inheritdoc/>
	public Matrix Projection
	{
		get => _projection;
		set
		{
			_projection = value;
			dirtyFlags |= DirtyFlags.ViewProjection;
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

		if ((dirtyFlags & DirtyFlags.ViewProjection) != 0)
		{
			_viewProjectionParam.SetValue(_view * _projection);
			dirtyFlags &= ~DirtyFlags.ViewProjection;
		}
	}

	private EffectParameter GetParameter(string name)
	{
		return Parameters[name]
			?? throw new InvalidOperationException($"Effect parameter '{name}' was not found.");
	}

	private static Effect LoadEffect()
	{
		return EffectsAssets.LoadEffect("Depth.efb");
	}
}
