using Microsoft.Xna.Framework;

namespace Nursia.Effects;

/// <summary>
/// Exposes additional transform properties beyond <see cref="IEffectTransforms"/>.
/// </summary>
public interface IEffectTransforms2 : IEffectTransforms
{
	/// <summary>
	/// Gets or sets the world-space position of the camera.
	/// </summary>
	Vector3 CameraPosition { get; set; }
}
