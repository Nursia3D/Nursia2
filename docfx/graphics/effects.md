# Effects

Effects derive from `Microsoft.Xna.Framework.Graphics.Effect` through
`Nursia.Effects.BaseEffect`.

## BaseEffect

`Nursia.Effects.BaseEffect` provides:

| Member | Description |
| --- | --- |
| `Camera Camera` | Camera used to render with the effect |
| `Matrix World` | World transform applied to geometry |
| `BlendState? BlendState` | Optional blend state |
| `DepthStencilState? DepthStencilState` | Optional depth-stencil state |
| `RasterizerState? RasterizerState` | Optional rasterizer state |
| `SamplerState? SamplerState` | Optional sampler state |

When an optional state is `null`, the renderer leaves the device state unchanged. When it is
not `null`, the renderer applies it for the draw and restores the previous state afterward.

`BaseEffect` tracks the `Camera.Version` that was last applied. Changing `Camera` or `World`, or
changing any camera property that increments `Camera.Version`, marks the transform parameters
dirty. On the next pass, the abstract `ApplyTransformParameters()` method runs to set the
transform parameters again (world, world-view-projection, and so on).

`Camera.Version` is incremented whenever a camera property invalidates the camera: position,
yaw, pitch, roll, aspect ratio, field of view, near plane, and far plane.

## BlinnPhongEffect

`Nursia.Effects.BlinnPhongEffect` is a Blinn-Phong effect for meshes. It exposes
properties for its effect parameters and tracks its own dirty flag, so parameter values are
pushed to the shader only when changed:

| Property | Description |
| --- | --- |
| `DiffuseColor` | Diffuse color of the rendered geometry |
| `SpecularColor` | Specular color of the rendered geometry |
| `SpecularPower` | Blinn-Phong specular power |
| `LightDirection` | Direction the directional light travels; normalized automatically |
| `LightColor` | Diffuse color of the directional light |
| `AmbientLightColor` | Ambient light color |

The effect always computes directional Blinn-Phong lighting.

## UnlitEffect

`Nursia.Effects.UnlitEffect` renders meshes without lighting.

| Property | Description |
| --- | --- |
| `DiffuseColor` | Diffuse color of the rendered geometry |

## Effect build pipeline

Effect sources live in `Source/Nursia/EffectsSource/`:

- `BlinnPhong.fx`
- `Unlit.fx`

Compiled effect binaries and generated build scripts are **not** stored in the repository.
They are generated locally into `Source/Nursia/EffectsSource/MonoGameOGL/` and ignored by git.

### Prerequisites

Install the effect tools (once):

```sh
dotnet tool install --global efscriptgen
dotnet tool install --global dotnet-mgfxc --version 3.8.6.1
```

Use an `mgfxc` version matching the MonoGame runtime package version (`3.8.6.1` here).

### Build

1. Generate the build scripts:

```sh
efscriptgen Source/Nursia/EffectsSource
```

2. Compile the effects:

On Windows:

```sh
Source/Nursia/EffectsSource/MonoGameOGL/compile_all.bat
```

Or invoke `mgfxc` directly:

```sh
mgfxc Source/Nursia/EffectsSource/BlinnPhong.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/BlinnPhong.efb /Profile:OpenGL
mgfxc Source/Nursia/EffectsSource/Unlit.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Unlit.efb /Profile:OpenGL
```

### Runtime loading

- `Nursia.MonoGame.csproj` embeds `EffectsSource/MonoGameOGL/bin/*.efb` as resources with logical
  name `Resources.Effects.<file name>`.
- Effects are loaded at runtime through XNAssets:
  `AssetManager.CreateResourceAssetManager(assembly, "Resources.Effects", false)`, then
  `LoadEffect(Nrs.GraphicsDevice, "BlinnPhong.efb")` or `"Unlit.efb"`.

Build the effects before running the sample or tests.
