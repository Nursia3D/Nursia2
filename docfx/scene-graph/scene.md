# Scene

`Nursia.SceneGraph.Scene` is the root container for a scene graph.

## Properties

| Property | Description |
| --- | --- |
| `Root` | Root `SceneNode` of the scene graph |

## Rendering

`Scene.Render(Renderer)` calls `Root.Render(renderer)`. The renderer frame must already be
open:

```csharp
renderer.Begin(camera, environment);
try
{
	renderer.Clear(Color.Black);
	scene.Render(renderer);
}
finally
{
	renderer.End();
}
```

## SceneNode.Render

`SceneNode.Render(Renderer)` is virtual. The base implementation renders all children.
`MeshNodeBase` overrides it to draw its mesh part with `GlobalTransform` as the world
transform, then renders its children.

```csharp
SceneNode root = new SceneNode();
root.AddChild(new BoxNode(new Vector3(2f)));
```
