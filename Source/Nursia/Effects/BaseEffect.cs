using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Base class for Nursia effects with optional graphics states.
/// </summary>
public abstract class BaseEffect : Effect
{
	/// <summary>
	/// Initializes a new instance of the <see cref="BaseEffect"/> class by cloning the specified effect.
	/// </summary>
	/// <param name="cloneSource">The effect to clone.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="cloneSource"/> is <see langword="null"/>.
	/// </exception>
	protected BaseEffect(Effect cloneSource)
		: base(cloneSource ?? throw new ArgumentNullException(nameof(cloneSource)))
	{
	}

	/// <summary>
	/// Gets or sets the optional blend state used when drawing with this effect.
	/// </summary>
	public BlendState? BlendState { get; set; }

	/// <summary>
	/// Gets or sets the optional depth-stencil state used when drawing with this effect.
	/// </summary>
	public DepthStencilState? DepthStencilState { get; set; }

	/// <summary>
	/// Gets or sets the optional rasterizer state used when drawing with this effect.
	/// </summary>
	public RasterizerState? RasterizerState { get; set; }
}
