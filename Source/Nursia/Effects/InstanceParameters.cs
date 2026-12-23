using Microsoft.Xna.Framework;

namespace Nursia.Effects;

/// <summary>
/// Holds per-instance renderer parameters for a single draw call.
/// </summary>
public sealed class InstanceParameters
{
	/// <summary>
	/// Gets or sets the world transform applied to geometry.
	/// </summary>
	public Matrix World { get; set; } = Matrix.Identity;

	/// <summary>
	/// Gets or sets the bone transforms for the skinned mesh being drawn, or
	/// <see langword="null"/> for a static mesh.
	/// </summary>
	public Matrix[]? SkinTransforms { get; set; }
}
