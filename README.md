# Nursia

Lightweight 3D rendering engine for MonoGame. Rendering only.

![Character sample](docfx/images/samples-character.png)

![Racing sample](docfx/images/samples-racing.png)

## Features

- Scene graph with `Scene`, `SceneNode`, `MeshNodeBase`, `ModelNode`, `InstancedMeshNode`, and built-in primitive nodes
- Explicit-effect renderer with deferred draw queueing, frustum culling, instanced draws, and effect interfaces for transforms, direct light, fog, screen buffers, depth buffers, skinning, and instancing
- Render environment with direct light, fog, and procedural sky settings
- Global graphics settings (`Nrs.GraphicsSettings.FxaaEnabled`)
- Effects: Blinn-Phong and unlit effects with skinned and instanced variants selected by `EffectVariant`, sky, terrain, water, and FXAA
- Skeletal mesh rendering with `ModelNode` and `DrModelInstance` (up to `Nrs.Constants.MaximumBones` = 72 bones per skinned draw)
- `ModelNode` per-part effects initialized automatically from `DrMaterial` (`BlinnPhongEffect` / `UnlitEffect`, skinned variants, color, texture, double-sided, and alpha blend)
- Instanced rendering with `InstancedMeshNode` sharing one mesh part across a per-instance transform list, with automatic instanced part effects
- `ModelNode` bone attachments for mounting child nodes to animated bones
- Character sample with layered animation, bone-attached sword, and Myra controls/stats/animation-tree panels
- Racing sample with a dense instanced forest, procedural terrain/water, AI opponents and car collisions, a marked start line and countdown, keyboard/gamepad controls, Myra debug UI, and a BepuPhysics2 vehicle
- Height-field terrain with LOD, skirts, and layered splat textures
- Water surfaces with animated normals, sky reflection, refraction, depth-based shorelines, and murkiness
- Free camera, render statistics, and debug views for wireframe, terrain LODs, bounding spheres, depth buffer, and screen buffer

## Documentation

See [docfx/](docfx/).

## Code metrics

| Project | Size | LoC |
| --- | ---: | ---: |
| Nursia.MonoGame | 163.9 KB | 6790 |
| Nursia.Tests | 60.9 KB | 2009 |
| Samples | 174.0 KB | 6550 |
| **Total** | **398.8 KB** | **15349** |

## License

MIT. Third-party licenses are in [Licenses/](Licenses/).
