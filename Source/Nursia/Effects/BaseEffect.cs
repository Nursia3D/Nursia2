using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Base class for Nursia effects with optional graphics states and renderer parameter binding.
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

	/// <summary>
	/// Gets the shader variant loaded by this effect.
	/// </summary>
	public EffectVariant Variant { get; protected set; } = EffectVariant.Default;

	/// <summary>
	/// Gets whether the effect requires the opaque scene color copy and renders after the
	/// opaque scene.
	/// </summary>
	public bool RequiresScreenBuffer { get; protected set; }

	/// <summary>
	/// Gets whether the effect requires the scene depth buffer.
	/// </summary>
	public bool RequiresDepthBuffer { get; protected set; }

	/// <summary>
	/// Copies the renderer-provided parameters used by this effect before drawing.
	/// </summary>
	/// <param name="parameters">The renderer parameters for the current draw call.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="parameters"/> is <see langword="null"/>.
	/// </exception>
	public abstract void SetParameters(RenderParameters parameters);
}
