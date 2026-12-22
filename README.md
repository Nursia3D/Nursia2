# Nursia

Lightweight 3D rendering engine for MonoGame. Rendering only.

![Primitives sample](docfx/images/samples-primitives.png)

![Terrain sample](docfx/images/samples-terrain.png)

## Features

- Scene graph with `Scene`, `SceneNode`, `MeshNodeBase`, and built-in primitive nodes
- Explicit-effect renderer with deferred draw queueing, frustum culling, and effect interfaces for transforms, direct light, fog, screen buffers, and depth buffers
- Render environment with direct light, fog, procedural sky, and FXAA settings
- Effects: Blinn-Phong, unlit, sky, terrain, water, and FXAA
- Height-field terrain with LOD, skirts, and layered splat textures
- Water surfaces with animated normals, sky reflection, refraction, depth-based shorelines, and murkiness
- Free camera, render statistics, and debug views for wireframe, terrain LODs, bounding spheres, depth buffer, and screen buffer

## Documentation

See [docfx/](docfx/).

## Code metrics

| Project | Size | LoC |
| --- | ---: | ---: |
| Nursia.MonoGame | 134.4 KB | 5730 |
| Nursia.Tests | 51.0 KB | 1649 |
| Samples | 42.5 KB | 1670 |
| **Total** | **227.9 KB** | **9049** |

## License

MIT. Third-party licenses are in [Licenses/](Licenses/).
