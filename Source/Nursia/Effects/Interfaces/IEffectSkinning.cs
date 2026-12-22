using Microsoft.Xna.Framework;

namespace Nursia.Effects;

/// <summary>
/// Exposes skinning transforms for effects that support skinned meshes.
/// </summary>
public interface IEffectSkinning
{
	/// <summary>
	/// Gets whether the effect was loaded for skinned meshes.
	/// </summary>
	bool IsSkinned { get; }

	/// <summary>
	/// Gets or sets the bone transforms used to skin the mesh.
	/// </summary>
	Matrix[]? SkinTransforms { get; set; }
}
