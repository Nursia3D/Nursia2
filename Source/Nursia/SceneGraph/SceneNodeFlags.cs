namespace Nursia.SceneGraph;

/// <summary>
/// Describes properties of a <see cref="SceneNode"/>.
/// </summary>
[Flags]
public enum SceneNodeFlags
{
	/// <summary>
	/// No flags are set.
	/// </summary>
	None = 0,

	/// <summary>
	/// The node is visual and can be rendered.
	/// </summary>
	Renderable = 1 << 0
}
