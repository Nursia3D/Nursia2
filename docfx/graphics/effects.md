# Effects

Effects derive directly from `Microsoft.Xna.Framework.Graphics.Effect`. Optional engine
interfaces let the renderer and scene graph configure effects without requiring a common base
class.

## IEffectTransforms

`Nursia.Effects.IEffectTransforms` exposes transform matrices that `Renderer` sets before
drawing, if the effect implements the interface:

| Member | Description |
| --- | --- |
| `Matrix World` | World transform applied to geometry |
| `Matrix View` | View matrix |
| `Matrix Projection` | Projection matrix |

## IEffectTransforms2

`Nursia.Effects.IEffectTransforms2` extends `IEffectTransforms` with additional transform
properties:

| Member | Description |
| --- | --- |
| `Vector3 CameraPosition` | World-space position of the camera |

Implementing effects track dirty state with their own flags enum and update shader parameters
lazily in `OnApply`, following the pattern used by MonoGame stock effects such as
`BasicEffect`.

## IEffectDirectLight

`Nursia.Effects.IEffectDirectLight` exposes directional light properties for effects that
support direct lighting. `Scene.Render` sets these properties on node effects implementing the
interface:

| Member | Description |
| --- | --- |
| `Vector3 AmbientLightColor` | Ambient light color |
| `Vector3 LightDirection` | Direction the directional light travels; normalized automatically |
| `Vector3 LightColor` | Diffuse color of the directional light |

## BlinnPhongEffect

`Nursia.Effects.BlinnPhongEffect` implements `IEffectTransforms2` and `IEffectDirectLight`.
It is a Blinn-Phong effect for meshes and tracks dirty flags so parameter values are pushed to
the shader only when changed:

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

`Nursia.Effects.UnlitEffect` implements `IEffectTransforms` and renders meshes without
lighting.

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
