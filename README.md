# Nursia

Lightweight 3D rendering engine for MonoGame. Rendering only.

![Primitives sample](docfx/images/samples-primitives.png)

![Terrain sample](docfx/images/samples-terrain.png)

## Features

- Scene graph with `Scene`, `SceneNode`, `MeshNodeBase`, `ModelNode`, and built-in primitive nodes
- Explicit-effect renderer with deferred draw queueing, frustum culling, and effect interfaces for transforms, direct light, fog, screen buffers, depth buffers, and skinning
- Render environment with direct light, fog, and procedural sky settings
- Global graphics settings (`Nrs.GraphicsSettings.FxaaEnabled`)
- Effects: Blinn-Phong and unlit effects with skinned variants, sky, terrain, water, and FXAA
- Skeletal mesh rendering with `ModelNode` and `DrModelInstance` (up to `Nrs.Constants.MaximumBones` = 72 bones per skinned draw)
- `ModelNode` per-part effects initialized automatically from `DrMaterial` (`BlinnPhongEffect` / `UnlitEffect`, skinned variants, color, texture, double-sided, and alpha blend)
- `ModelNode` bone attachments for mounting child nodes to animated bones
- Character sample with layered animation, bone-attached sword, and Myra controls/stats/animation-tree panels
- Height-field terrain with LOD, skirts, and layered splat textures
- Water surfaces with animated normals, sky reflection, refraction, depth-based shorelines, and murkiness
- Free camera, render statistics, and debug views for wireframe, terrain LODs, bounding spheres, depth buffer, and screen buffer

## Documentation

See [docfx/](docfx/).

## Code metrics

| Project | Size | LoC |
| --- | ---: | ---: |
| Nursia.MonoGame | 154.2 KB | 6426 |
| Nursia.Tests | 58.2 KB | 1914 |
| Samples | 102.1 KB | 3786 |
| **Total** | **314.5 KB** | **12126** |

## License

MIT. Third-party licenses are in [Licenses/](Licenses/).
