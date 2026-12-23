using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Writes projected depth for the opaque scene into the red channel of a render target.
/// </summary>
internal sealed class DepthEffect : BaseEffect
{
	[Flags]
	private enum DirtyFlags
	{
		None = 0,
		World = 1 << 0,
		ViewProjection = 1 << 1,
		Skinning = 1 << 2,
		All = World | ViewProjection | Skinning
	}

	private readonly EffectParameter _worldParam;
	private readonly EffectParameter _viewProjectionParam;
	private readonly EffectParameter? _bonesParam;

	private Matrix _world = Matrix.Identity;
	private Matrix _view = Matrix.Identity;
	private Matrix _projection = Matrix.Identity;
	private Matrix[]? _skinTransforms;
	private DirtyFlags dirtyFlags = DirtyFlags.All;

	public DepthEffect(EffectVariant variant = EffectVariant.Default)
		: base(LoadEffect(variant))
	{
		Variant = variant;
		_worldParam = GetParameter("World");
		_viewProjectionParam = GetParameter("ViewProjection");
		_bonesParam = Variant == EffectVariant.Skinned ? GetParameter("Bones") : null;
	}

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
	public override void SetEffectParameters(EffectParameters parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);

		View = parameters.View;
		Projection = parameters.Projection;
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

		if ((dirtyFlags & DirtyFlags.Skinning) != 0)
		{
			if (_bonesParam is not null && _skinTransforms is { Length: > 0 })
			{
				_bonesParam.SetValue(_skinTransforms);
			}

			dirtyFlags &= ~DirtyFlags.Skinning;
		}
	}

	private EffectParameter GetParameter(string name)
	{
		return Parameters[name]
			?? throw new InvalidOperationException($"Effect parameter '{name}' was not found.");
	}

	private static Effect LoadEffect(EffectVariant variant)
	{
		return EffectsAssets.LoadEffect("Depth.efb", variant);
	}
}
