# Nursia

Lightweight 3D rendering engine for MonoGame. Rendering only.

![Primitives sample](docfx/images/samples-primitives.png)

![Terrain sample](docfx/images/samples-terrain.png)

## Features

- Scene graph with `Scene`, `SceneNode`, `MeshNodeBase`, and built-in primitive nodes
- Explicit-effect renderer with deferred draw queueing, frustum culling, and effect interfaces for transforms, direct light, fog, screen buffers, and depth buffers
- Render environment with direct light, fog, and procedural sky settings
- Effects: Blinn-Phong, unlit, sky, terrain, and water
- Height-field terrain with LOD, skirts, and layered splat textures
- Water surfaces with animated normals, sky reflection, refraction, depth-based shorelines, and murkiness
- Free camera, render statistics, and debug views for wireframe, terrain LODs, bounding spheres, depth buffer, and screen buffer

## Documentation

See [docfx/](docfx/).

## Code metrics

| Project | Size | LoC |
| --- | ---: | ---: |
| Nursia.MonoGame | 131.2 KB | 5589 |
| Nursia.Tests | 50.1 KB | 1623 |
| Samples | 41.7 KB | 1634 |
| **Total** | **223.1 KB** | **8846** |

## License

MIT. Third-party licenses are in [Licenses/](Licenses/).
