namespace Nursia.Effects;

/// <summary>
/// Selects the shader variant used by an effect.
/// </summary>
public enum EffectVariant
{
	/// <summary>
	/// Static meshes.
	/// </summary>
	Default,

	/// <summary>
	/// Skinned meshes.
	/// </summary>
	Skinned,

	/// <summary>
	/// Instanced meshes.
	/// </summary>
	Instanced
}
