namespace Nursia.Materials;

/// <summary>
/// Declares renderer buffer requirements for a material.
/// </summary>
[Flags]
public enum MaterialFlags
{
	/// <summary>
	/// No additional buffer requirements.
	/// </summary>
	None = 0,

	/// <summary>
	/// The material requires the scene depth buffer.
	/// </summary>
	RequiresDepthBuffer = 1 << 0,

	/// <summary>
	/// The material renders after the opaque scene and requires the scene color copy.
	/// </summary>
	RequiresScreenBuffer = 1 << 1
}
