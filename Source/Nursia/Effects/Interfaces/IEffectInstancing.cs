namespace Nursia.Effects;

/// <summary>
/// Exposes instancing support for effects that render instanced mesh parts.
/// </summary>
public interface IEffectInstancing
{
	/// <summary>
	/// Gets whether the effect was loaded for instanced meshes.
	/// </summary>
	bool IsInstanced { get; }
}
