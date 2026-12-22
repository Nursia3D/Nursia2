using Microsoft.Xna.Framework;

namespace Nursia.Effects;

/// <summary>
/// Exposes transform matrices that the renderer sets before drawing.
/// </summary>
public interface IEffectTransforms
{
	/// <summary>
	/// Gets or sets the world transform applied to geometry.
	/// </summary>
	Matrix World { get; set; }

	/// <summary>
	/// Gets or sets the view matrix.
	/// </summary>
	Matrix View { get; set; }

	/// <summary>
	/// Gets or sets the projection matrix.
	/// </summary>
	Matrix Projection { get; set; }
}
