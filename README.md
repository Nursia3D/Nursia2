# Nursia

Lightweight 3D rendering engine for MonoGame. Rendering only.

![Primitives sample](docfx/images/samples-primitives.png)

![Terrain sample](docfx/images/samples-terrain.png)

## Features

- Scene graph with `Scene`, `SceneNode`, `MeshNodeBase`, and built-in primitive nodes
- Explicit-effect renderer with deferred draw queueing, frustum culling, and effect interfaces for transforms, direct light, fog, screen buffers, and depth buffers
- Render environment with direct light, fog, and procedural sky settings
- Global graphics settings (`Nrs.GraphicsSettings.FxaaEnabled`)
- Effects: Blinn-Phong, unlit, sky, terrain, water, and FXAA
- Height-field terrain with LOD, skirts, and layered splat textures
- Water surfaces with animated normals, sky reflection, refraction, depth-based shorelines, and murkiness
- Free camera, render statistics, and debug views for wireframe, terrain LODs, bounding spheres, depth buffer, and screen buffer

## Documentation

See [docfx/](docfx/).

## Code metrics

| Project | Size | LoC |
| --- | ---: | ---: |
| Nursia.MonoGame | 134.5 KB | 5734 |
| Nursia.Tests | 51.1 KB | 1658 |
| Samples | 42.3 KB | 1650 |
| **Total** | **227.9 KB** | **9042** |

## License

MIT. Third-party licenses are in [Licenses/](Licenses/).
