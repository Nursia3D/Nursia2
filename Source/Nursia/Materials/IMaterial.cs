using Nursia.Effects;

namespace Nursia.Materials;

/// <summary>
/// Defines a material that provides and configures the effects used to render geometry.
/// </summary>
public interface IMaterial
{
	/// <summary>
	/// Gets the effect used to render the material with the specified shader variant.
	/// </summary>
	/// <param name="variant">The shader variant required by the draw call.</param>
	/// <returns>The effect configured for the requested variant.</returns>
	BaseEffect GetEffect(EffectVariant variant);

	/// <summary>
	/// Applies material-level parameters to the specified effect before a draw call.
	/// </summary>
	/// <param name="effect">The effect that will be used for the draw call.</param>
	void Apply(BaseEffect effect);
}
