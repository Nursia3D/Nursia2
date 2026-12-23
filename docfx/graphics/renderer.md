# Renderer

`Nursia.Graphics.Renderer` draws `DigitalRiseModel.DrModelMeshPart` objects using
`Nursia.Materials.IMaterial` instances. The material is always provided with the mesh part and
resolves the effect for the required shader variant; the renderer has no default material. Mesh
parts can be drawn once or instanced at multiple transforms.

## Construction

Create the renderer with `new Renderer()`. Rendering uses `Nrs.GraphicsDevice`, so `Nrs.Game`
must be set before clearing or drawing.

## RenderEnvironment

`Nursia.Graphics.RenderEnvironment` holds environment settings applied by the renderer. It
contains direct light, fog, and sky properties, with defaults matching
`RenderEnvironment.Default`:

| Property | Description |
| --- | --- |
| `Vector3 LightDirection` | Direction the direct light travels; normalized automatically |
| `Vector3 LightColor` | Color of the direct light |
| `Vector3 AmbientLightColor` | Ambient light color |
| `bool FogEnabled` | Whether fog is enabled |
| `float FogStart` | Distance from the camera at which fogging begins |
| `float FogEnd` | Distance from the camera at which fogging is fully applied |
| `Vector3 FogColor` | Color of the fog |
| `bool SkyEnabled` | Whether the procedural sky is rendered |
| `Vector3 SkyZenithColor` | Sky color at the zenith |
| `Vector3 SkyHorizonColor` | Sky color at the horizon |
| `Vector3 SkyGroundColor` | Sky color below the horizon |
| `float SkySunSize` | Angular radius of the sun disc in radians |
| `float SkyAtmosphereStrength` | Strength of atmospheric haze and sun glow |

The sun direction is the opposite of `LightDirection`, and the sun color is `LightColor`.

`RenderEnvironment.Default` provides a shared default environment.

## Frame lifecycle

1. `Begin(Camera, RenderEnvironment)` sets the frame camera and environment, resets
   `Statistics`, restores the default opaque blend state, default depth-stencil state, and
   `RasterizerState.CullCounterClockwise`, and starts a frame.
2. `Clear(color)` clears the color and depth buffers.
3. `EnqueuePart(part, world, material)` culls the mesh part against the camera frustum using
   `part.BoundingSphere` transformed by `world` and queues the visible draw. Draws whose
   material sets `MaterialFlags.RequiresScreenBuffer` go to the secondary screen-buffer list; all other
   draws go to the opaque list. Culled parts are skipped without affecting `Statistics`. The
   overload `EnqueuePart(part, world, material, skinTransforms)` supplies bone transforms for
   skinned parts; skinned parts require a non-empty transform array of at most
   `Nrs.Constants.MaximumBones` entries and a material that returns an effect whose `Variant` is
   `EffectVariant.Skinned`. Static parts request `EffectVariant.Default`. Non-instanced parts
   request a non-instanced variant.
   `EnqueueInstancedPart(part, world, material, instanceTransforms)` queues one instanced draw
   for a static mesh part and a list of node-local instance transforms. Each instance is
   transformed by `instance * world` for frustum culling; if any instance is visible, the draw is
   queued. Instanced draws request `EffectVariant.Instanced` from the material and reject skinned
   parts.
4. `End()` renders the queued draws and finishes the frame. The procedural sky is rendered
   automatically when `RenderEnvironment.SkyEnabled` is true. If the screen-buffer list is
   empty and FXAA is disabled, the sky and opaque list render directly to the current target.
   Otherwise `End()`:
   - renders a depth pass for the opaque list when any queued material sets
     `MaterialFlags.RequiresDepthBuffer`;
   - renders the sky and opaque list into an offscreen color target;
   - copies the opaque color into the screen map and renders the screen-buffer list into the
     preserved target with depth testing, passing `ScreenBuffer` and `DepthBuffer` through
     `EffectParameters`;
   - presents the composed result to the current target, through `FxaaEffect` when
     `Nrs.GraphicsSettings.FxaaEnabled` is true or a plain blit otherwise.

During `Begin`, the renderer fills frame-wide `EffectParameters` (`View`, `Projection`,
`CameraPosition`, direct light and fog values from `RenderEnvironment`). Before each pass, each
internal `DrawItemList` assigns every draw item's `Effect` (the matching depth effect for the
depth pass, or the material effect resolved with `IMaterial.GetEffect(variant)` for visual
passes) and sorts its queued draws in place, without allocations, by `Effect.Id`. It calls
`SetEffectParameters(EffectParameters)` only when the effect id changes, sets the pass's screen
and depth buffers, calls `SetInstanceParameters(InstanceParameters)` with the draw's `World` and
`SkinTransforms` before every draw, and calls `IMaterial.Apply(Effect)` for each visual
draw. Non-null material `BlendState`, `DepthStencilState`, and `RasterizerState` values override
the frame's default states for the draw and are restored afterward.

The frame must be ended even if drawing throws:

```csharp
renderer.Begin(camera, environment);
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

Scenes without screen-buffer effects render directly to the current target only when FXAA is
disabled; the offscreen pipeline is used when the screen-buffer list is non-empty or
`Nrs.GraphicsSettings.FxaaEnabled` is true. A depth buffer is only created when a queued material
sets `MaterialFlags.RequiresDepthBuffer`. The depth pass uses `Depth_SKINNED.efb` for skinned parts,
`Depth_INSTANCED.efb` for instanced parts, and `Depth.efb` for static parts.

Instanced draws upload transposed instance matrices to a renderer-owned dynamic vertex buffer
and bind it as a second vertex stream with an instance frequency of 1. The per-instance stream
uses `BLENDWEIGHT` elements 0..3. Instanced draw statistics count the draw call once per pass and
multiply primitive/triangle or line counts by the instance count.

## Lighting and fog

Lighting, fog, and effect-level parameters are supplied by `RenderEnvironment` and materials.
`Renderer` passes the direct light and fog values from `RenderEnvironment` to effects through
`EffectParameters`, and calls each material's `Apply` method to set material-level values.

## Debug rendering

- `Nrs.Debug.Wireframe` switches the frame's default rasterizer state to wireframe fill mode.
  When enabled, material-provided `RasterizerState` values are ignored so wireframe mode cannot be
  overridden.
- `Nrs.Debug.ShowBoundingSpheres` draws the transformed bounding sphere of each rendered mesh
  part using a yellow line sphere. For instanced draws, a sphere is drawn for every visible
  instance.
- `Nrs.Debug.RenderType` selects what the frame visualizes: `Normal` renders the scene,
  `DepthBuffer` shows the scene depth buffer, and `ScreenBuffer` shows the opaque scene buffer
  before the screen-buffer pass.

## Statistics

`Statistics` reports `DrawCalls`, `Triangles`, `Lines`, and `EffectSwitches` for the current or
last frame. `EffectSwitches` counts the times the active draw-item effect changes, including the
first effect bound in each queued pass.

## Disposal

Call `Dispose()` when the renderer is no longer needed.
