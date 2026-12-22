# Nursia

Nursia is a lightweight 3D rendering engine for MonoGame. Its scope is rendering only.

![Cube sample](images/samples-cube.png)

## Features

- Free camera defined by position and yaw, pitch, roll (`Nursia.Graphics.Camera`)
- Basic renderer for `DrModelInstance` models (`Nursia.Graphics.Renderer`)
- Render statistics (`Nursia.Graphics.RenderStatistics`)
- Basic scene graph (`Nursia.SceneGraph.SceneNode`)
- Mesh nodes and primitive nodes (`BoxNode`, `SphereNode`, `PlaneNode`, etc.)
- Global game and graphics device access (`Nursia.Nrs`)

## Technology

- C# 12
- .NET 8
- MonoGame (backend selected by the application)
- DigitalRiseModel — 3D model representation
