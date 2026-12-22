# Renderer

`Nursia.Graphics.Renderer` draws `DigitalRiseModel.DrModelMeshPart` objects using a
`BaseEffect`. The effect is always provided with the mesh part; the renderer has no default
effect.

## Construction

Create the renderer with `new Renderer()`. Rendering uses `Nrs.GraphicsDevice`, so `Nrs.Game`
must be set before clearing or drawing.

## Frame lifecycle

1. `Begin(Camera)` saves the current blend, depth-stencil and rasterizer states, resets
   `Statistics` and starts a frame.
2. `Clear(color)` clears the color and depth buffers.
3. `Draw(part, world, effect)` draws a mesh part with the given effect.
4. `End()` restores the saved graphics device states.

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
does not modify effect lighting.

## States

For each mesh part, the renderer applies any non-null optional state from the effect
(`BlendState`, `DepthStencilState`, `RasterizerState`, `SamplerState`) and restores the
previous device state afterward. Null states are left unchanged.

## Statistics

`Statistics` reports `DrawCalls`, `Triangles` and `Lines` for the current or last frame.

## Disposal

Call `Dispose()` when the renderer is no longer needed.
