# SceneNode

`Nursia.SceneGraph.SceneNode` is the base class for nodes in a scene graph hierarchy.

## Hierarchy

| Member | Description |
| --- | --- |
| `Parent` | Parent node, or `null` for a root; setter is internal |
| `Children` | Read-only list of child nodes |
| `AddChild(SceneNode)` | Adds a child; reparents it if it already has a parent; rejects cycles |
| `RemoveChild(SceneNode)` | Removes a child and clears its parent |

`AddChild` throws `ArgumentNullException` for a `null` node and `InvalidOperationException` when
adding the node would create a cycle.

## Transforms

| Property | Description |
| --- | --- |
| `LocalTransform` | Transform relative to the parent node |
| `GlobalTransform` | World-space transform, calculated on demand |

`GlobalTransform` equals `LocalTransform` for a root node, otherwise
`LocalTransform * Parent.GlobalTransform`. It is cached and invalidated when a transform changes
or the hierarchy changes.

## Metadata

`Tag` stores optional user-defined data associated with the node and defaults to `null`.

## Rendering

`Render(Renderer)` is virtual. The base implementation renders all children. `MeshNodeBase`
overrides it to draw its mesh part with `GlobalTransform`, then renders its children. See
[Scene](scene.md) for the scene-level render entry point.

## Flags

`SceneNodeFlags` is a flags enum describing node properties:

| Value | Description |
| --- | --- |
| `None` | No flags are set (default) |
| `Renderable` | The node is visual and can be rendered |

## Example

```csharp
using Microsoft.Xna.Framework;
using Nursia.SceneGraph;

var root = new SceneNode
{
	LocalTransform = Matrix.CreateTranslation(0f, 0f, 0f)
};
var child = new SceneNode
{
	Flags = SceneNodeFlags.Renderable,
	LocalTransform = Matrix.CreateTranslation(0f, 2f, 0f)
};

root.AddChild(child);

Vector3 worldPosition = child.GlobalTransform.Translation;
```
