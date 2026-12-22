# Nursia

Nursia is a lightweight 3D rendering engine for MonoGame. Its scope is rendering only.

![Primitives sample](images/samples-primitives.png)

## Features

- Free camera defined by position and yaw, pitch, roll (`Nursia.Graphics.Camera`)
- Renderer for mesh parts with explicit effects (`Nursia.Graphics.Renderer`)
- Render environment with direct light, fog, and procedural sky settings
  (`Nursia.Graphics.RenderEnvironment`, with `RenderEnvironment.Default`)
- Global graphics settings (`Nrs.GraphicsSettings.FxaaEnabled`)
- Effects framework with `IEffectTransforms`, `IEffectTransforms2`, `IEffectDirectLight`,
  `IEffectSkinning`, `IEffectInstancing`, `EffectVariant`, `BlinnPhongEffect`, `FxaaEffect`,
  `SkyEffect`, `UnlitEffect`, and `WaterEffect` (`Nursia.Effects`), plus `IEffectFog` support
- Render statistics (`Nursia.Graphics.RenderStatistics`)
- Basic scene graph with `Scene`, `SceneNode`, mesh nodes, model nodes, and instanced mesh nodes
  (`Nursia.SceneGraph`)
- Model nodes rendering `DrModelInstance` with skinned meshes (`ModelNode`)
- Instanced rendering with `InstancedMeshNode` and `EffectVariant.Instanced` shader variants
- Racing sample with a dense instanced forest, procedural terrain/water, AI opponents with car
  collisions, a marked start line and countdown, Myra UI, and BepuPhysics2 vehicle physics
  (`Samples/RacingGame`)
- Mesh nodes and primitive nodes (`BoxNode`, `SphereNode`, `PlaneNode`, etc.)
- Skinned Blinn-Phong and unlit rendering with up to `Nrs.Constants.MaximumBones` (72) bones
  per skinned draw
- Height-field terrain with LOD, skirts, and layered textures (`TerrainNode`, `TerrainEffect`,
  and related classes in `Nursia.SceneGraph.Landscape`)
- Water surface node with shorelines, refraction, and sky reflection (`WaterNode`,
  `WaterSettings`, and `WaterEffect` in `Nursia.SceneGraph.Water` / `Nursia.Effects`)
- Global game and graphics device access (`Nursia.Nrs`)

## Technology

- C# 12
- .NET 8
- MonoGame (backend selected by the application)
- DigitalRiseModel — 3D model representation
