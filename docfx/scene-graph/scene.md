# Scene

`Nursia.SceneGraph.Scene` is the root container for a scene graph and lighting settings.

## Properties

| Property | Description |
| --- | --- |
| `Root` | Root `SceneNode` of the scene graph |
| `SunLightDirection` | Direction the sun light travels; normalized automatically |
| `SunLightColor` | Color of the sun light |
| `AmbientLightColor` | Ambient light color |

## Rendering

`Scene.Render(Renderer)` applies the scene sun light settings to `IEffectDirectLight` effects
and calls `Root.Render(renderer)`. The renderer frame must already be open:

```csharp
renderer.Begin(camera);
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
