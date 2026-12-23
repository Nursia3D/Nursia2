using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Base class for Nursia effects with renderer parameter binding and render feature flags.
/// </summary>
public abstract class BaseEffect : Effect
{
	private static int s_nextId;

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
		Id = ++s_nextId;
	}

	/// <summary>
	/// Gets the unique identifier of this effect.
	/// </summary>
	public int Id { get; }

	/// <summary>
	/// Gets the shader variant loaded by this effect.
	/// </summary>
	public EffectVariant Variant { get; protected set; } = EffectVariant.Default;

	/// <summary>
	/// Applies effect-level renderer parameters used by this effect for a pass.
	/// </summary>
	/// <param name="parameters">The effect-level parameters for the current pass.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="parameters"/> is <see langword="null"/>.
	/// </exception>
	public abstract void SetEffectParameters(EffectParameters parameters);

	/// <summary>
	/// Applies per-instance renderer parameters used by this effect for a draw call.
	/// </summary>
	/// <param name="parameters">The instance-level parameters for the current draw.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="parameters"/> is <see langword="null"/>.
	/// </exception>
	public abstract void SetInstanceParameters(InstanceParameters parameters);
}
