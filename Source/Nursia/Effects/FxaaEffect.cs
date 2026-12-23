using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Full-screen FXAA post-processing effect.
/// </summary>
public sealed class FxaaEffect : BaseEffect
{
	[Flags]
	private enum DirtyFlags
	{
		None = 0,
		SourceTexture = 1 << 0,
		InverseResolution = 1 << 1,
		All = SourceTexture | InverseResolution
	}

	private readonly EffectParameter _sourceTextureParam;
	private readonly EffectParameter _inverseResolutionParam;

	private Texture2D? _sourceTexture;
	private Vector2 _inverseResolution = new(1f / 1280f, 1f / 720f);
	private DirtyFlags dirtyFlags = DirtyFlags.All;

	/// <summary>
	/// Initializes a new instance of the <see cref="FxaaEffect"/> class.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Nrs.Game"/> has not been set.
	/// </exception>
	public FxaaEffect()
		: base(LoadEffect())
	{
		_sourceTextureParam = GetParameter("SourceTexture");
		_inverseResolutionParam = GetParameter("InverseResolution");
	}

	/// <summary>
	/// Gets or sets the source image sampled by the effect.
	/// </summary>
	public Texture2D? SourceTexture
	{
		get => _sourceTexture;
		set
		{
			if (ReferenceEquals(_sourceTexture, value))
			{
				return;
			}

			_sourceTexture = value;
			dirtyFlags |= DirtyFlags.SourceTexture;
		}
	}

	/// <summary>
	/// Gets or sets the texel size of the source image.
	/// </summary>
	public Vector2 InverseResolution
	{
		get => _inverseResolution;
		set
		{
			if (_inverseResolution == value)
			{
				return;
			}

			_inverseResolution = value;
			dirtyFlags |= DirtyFlags.InverseResolution;
		}
	}

	/// <inheritdoc/>
	public override void SetParameters(RenderParameters parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);
	}

	/// <inheritdoc/>
	protected override void OnApply()
	{
		base.OnApply();

		if ((dirtyFlags & DirtyFlags.SourceTexture) != 0)
		{
			_sourceTextureParam.SetValue(_sourceTexture ?? Resources.WhiteTexture);
			dirtyFlags &= ~DirtyFlags.SourceTexture;
		}

		if ((dirtyFlags & DirtyFlags.InverseResolution) != 0)
		{
			_inverseResolutionParam.SetValue(_inverseResolution);
			dirtyFlags &= ~DirtyFlags.InverseResolution;
		}
	}

	private EffectParameter GetParameter(string name)
	{
		return Parameters[name]
			?? throw new InvalidOperationException($"Effect parameter '{name}' was not found.");
	}

	private static Effect LoadEffect()
	{
		return EffectsAssets.LoadEffect("Fxaa.efb");
	}
}
