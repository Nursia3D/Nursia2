# Renderer

`Nursia.Graphics.Renderer` draws `DigitalRiseModel.DrModelInstance` objects using MonoGame's
`BasicEffect`. It manages graphics device state for the duration of a frame.

## Construction

Create the renderer with `new Renderer()`. It uses `Nrs.GraphicsDevice`, so `Nrs.Game` must be
set before constructing the renderer.

## Frame lifecycle

1. `Begin(Camera)` or `Begin(view, projection)` saves the current blend, depth-stencil and
   rasterizer states, resets `Statistics` and starts a frame.
2. `Clear(color)` clears the color and depth buffers.
3. `Draw(instance)` or `Draw(instance, world)` draws a model instance.
4. `End()` restores the saved graphics device states.

The frame must be ended even if drawing throws:

```csharp
renderer.Begin(camera);
try
{
	renderer.Clear(new Color(24, 28, 36));
	renderer.Draw(instance, Matrix.CreateRotationY(angle));
}
finally
{
	renderer.End();
}
```

## Lighting

| Property | Description |
| --- | --- |
| `LightingEnabled` | Enables or disables lighting for lit materials |
| `AmbientLightColor` | Ambient light color |
| `LightDirection` | Direction the directional light travels (normalized automatically) |
| `LightColor` | Diffuse color of the directional light |

## Materials and primitives

- `DrMaterial.BaseColorFactor` sets the part color.
- `DrMaterial.Unlit` disables lighting for the part.
- `DrMaterial.DoubleSided` disables backface culling.
- A `RasterizerState` stored in `DrModelMeshPart.Tag` overrides the rasterizer state.
- Line primitives are drawn without lighting and with culling disabled.

## Statistics

`Statistics` reports `DrawCalls`, `Triangles` and `Lines` for the current or last frame.

## Disposal

Call `Dispose()` when the renderer is no longer needed to release its effect.
