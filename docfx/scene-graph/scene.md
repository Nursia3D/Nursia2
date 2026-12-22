# Scene

`Nursia.SceneGraph.Scene` is the root container for a scene graph.

## Properties

| Property | Description |
| --- | --- |
| `Root` | Root `SceneNode` of the scene graph |
| `Environment` | `RenderEnvironment` used when rendering the scene |

## Rendering

`Scene.Render(Renderer)` queues the scene graph draw calls; `Renderer.End` renders the procedural
sky (from `RenderEnvironment`), the queued opaque draws, and the screen-buffer pass. The
renderer frame must already be open; pass `scene.Environment` to `Renderer.Begin`:

```csharp
renderer.Begin(camera, scene.Environment);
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
transform, then renders its children. `ModelNode` queues every mesh part of a
`DrModelInstance`, applying skin transforms to skinned parts and parent-bone transforms to
static parts, then renders its children.

```csharp
SceneNode root = new SceneNode();
root.AddChild(new BoxNode(new Vector3(2f)));
```
