using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;

namespace Nursia.Materials;

/// <summary>
/// Base class for materials that provides optional graphics state overrides.
/// </summary>
public abstract class BaseMaterial : IMaterial
{
	/// <inheritdoc/>
	public abstract MaterialFlags Flags { get; }

	/// <inheritdoc/>
	public BlendState? BlendState { get; set; }

	/// <inheritdoc/>
	public DepthStencilState? DepthStencilState { get; set; }

	/// <inheritdoc/>
	public RasterizerState? RasterizerState { get; set; }

	/// <inheritdoc/>
	public abstract BaseEffect GetEffect(EffectVariant variant);

	/// <inheritdoc/>
	public abstract void Apply(BaseEffect effect);
}
