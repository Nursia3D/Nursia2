# Nursia

Nursia is a lightweight 3D rendering engine for MonoGame. Its scope is rendering only.

![Primitives sample](images/samples-primitives.png)

## Features

- Free camera defined by position and yaw, pitch, roll (`Nursia.Graphics.Camera`)
- Basic renderer for `DrModelInstance` models (`Nursia.Graphics.Renderer`)
- Effects framework with `BaseEffect` and `BlinnPhongEffect` (`Nursia.Effects`)
- Render statistics (`Nursia.Graphics.RenderStatistics`)
- Basic scene graph with `Scene`, `SceneNode`, and primitive mesh nodes (`Nursia.SceneGraph`)
- Mesh nodes and primitive nodes (`BoxNode`, `SphereNode`, `PlaneNode`, etc.)
- Global game and graphics device access (`Nursia.Nrs`)

## Technology

- C# 12
- .NET 8
- MonoGame (backend selected by the application)
- DigitalRiseModel — 3D model representation
