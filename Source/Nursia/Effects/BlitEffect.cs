using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Copies a texture to a full-screen target.
/// </summary>
internal sealed class BlitEffect : BaseEffect
{
	private readonly EffectParameter _sourceParam;
	private Texture2D? _source;
	private bool _parametersDirty = true;

	public BlitEffect()
		: base(LoadEffect())
	{
		_sourceParam = GetParameter("SourceMap");
	}

	public void SetSource(Texture2D source)
	{
		ArgumentNullException.ThrowIfNull(source);

		if (ReferenceEquals(_source, source))
		{
			return;
		}

		_source = source;
		_parametersDirty = true;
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

		if (_parametersDirty)
		{
			_sourceParam.SetValue(_source ?? Resources.WhiteTexture);
			_parametersDirty = false;
		}
	}

	private EffectParameter GetParameter(string name)
	{
		return Parameters[name]
			?? throw new InvalidOperationException($"Effect parameter '{name}' was not found.");
	}

	private static Effect LoadEffect()
	{
		return EffectsAssets.LoadEffect("Blit.efb");
	}
}
