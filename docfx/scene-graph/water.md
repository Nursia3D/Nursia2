# Water

`Nursia.SceneGraph.Water` provides a flat water surface node with animated ripple normals,
Fresnel sky reflection, sun specular, shoreline blending, and screen-space refraction.

## WaterSettings

`WaterSettings` describes the appearance of a `WaterNode`:

| Property | Description |
| --- | --- |
| `WaterNormalMap NormalMap` | Normal map preset: `Lake` or `Ocean` |
| `WaterTint` | Tint multiplied with the refracted scene color |
| `WaterColor` | Color deep water fades toward |
| `MurkinessStart` | Water depth where murkiness begins |
| `MurkinessFactor` | Rate at which deeper water fades toward `WaterColor` |
| `WaveStrength` | Strength of the normal-map ripples |
| `SpecularPower` | Specular highlight power |
| `NormalTiling` | Normal-map tiling factor |

## WaterNode

`WaterNode` derives from `SceneNode` and renders a `Width` x `Depth` water plane in the XZ
plane. Position and orient it with `LocalTransform`:

```csharp
var water = new WaterNode(4096f, 4096f, new WaterSettings
{
	NormalMap = WaterNormalMap.Lake,
	WaveStrength = 0.55f,
	NormalTiling = 0.16f
})
{
	LocalTransform = Matrix.CreateTranslation(0f, 120f, 0f),
	Time = 0f
};

scene.Root.AddChild(water);
```

| Member | Description |
| --- | --- |
| `Width`, `Depth` | Plane dimensions along X and Z |
| `Settings` | `WaterSettings` appearance settings; delegates to `Material` |
| `Time` | Elapsed animation time in seconds; delegates to `Material` |
| `Material` | `WaterMaterial` used to draw the water |
| `Render(Renderer)` | Queues the water plane draw; the material's `WaterEffect` places it in the renderer's screen-buffer list |
| `Dispose()` | Releases the plane mesh |

When a scene contains a `WaterNode`, `Scene.Render` queues the scene graph draws and
`Renderer.End` renders the sky, opaque scene, and depth into offscreen targets, copies the
opaque color into the screen map, draws the water with depth testing and alpha blending through
its screen-buffer/depth-buffer requirements, and presents the composed result.

See `WaterMaterial` and `WaterEffect` in
[Effects and Materials](../graphics/effects.md#materials) and the
[Terrain sample](../samples/terrain.md) for a working lake.
