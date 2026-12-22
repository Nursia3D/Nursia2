# Renderer

`Nursia.Graphics.Renderer` draws `DigitalRiseModel.DrModelMeshPart` objects using any
`Microsoft.Xna.Framework.Graphics.Effect`. The effect is always provided with the mesh part;
the renderer has no default effect.

## Construction

Create the renderer with `new Renderer()`. Rendering uses `Nrs.GraphicsDevice`, so `Nrs.Game`
must be set before clearing or drawing.

## Frame lifecycle

1. `Begin(Camera)` sets the frame camera, resets `Statistics` and starts a frame.
2. `Clear(color)` clears the color and depth buffers.
3. `Draw(part, world, effect)` draws a mesh part with the given effect. The renderer sets
   `World`, `View`, and `Projection` on effects implementing `IEffectTransforms`, and
   `CameraPosition` on effects implementing `IEffectTransforms2`.
4. `End()` finishes the frame.

The frame must be ended even if drawing throws:

```csharp
renderer.Begin(camera);
try
{
	renderer.Clear(new Color(24, 28, 36));
	scene.Render(renderer);
}
finally
{
	renderer.End();
}
```

## Lighting

Lighting and material parameters belong to the effect attached to the mesh node; the renderer
does not modify effect lighting. `Scene.Render` applies sun light settings to effects that
implement `IEffectDirectLight`.

## Statistics

`Statistics` reports `DrawCalls`, `Triangles` and `Lines` for the current or last frame.

## Disposal

Call `Dispose()` when the renderer is no longer needed.
