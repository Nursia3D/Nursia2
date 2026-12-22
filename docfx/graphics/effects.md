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
| `UseLighting` | Enables or disables lighting |
| `LightDirection` | Direction the directional light travels; normalized automatically |
| `LightColor` | Diffuse color of the directional light |
| `AmbientLightColor` | Ambient light color |

It renders with a directional Blinn-Phong light:

- Diffuse color: `DrMaterial.BaseColorFactor`
- Specular color: interpolated from `0.04` to the base color by `DrMaterial.MetallicFactor`
- Specular power: `(1 - RoughnessFactor) * 128 + 1`
- Unlit parts, line primitives, and parts without normals bypass lighting

The effect binary is embedded in the assembly and loaded through XNAssets.

## Effect build pipeline

- Source: `Source/Nursia/EffectsSource/BlinnPhong.fx`
- Build scripts: generated with `efscriptgen Source/Nursia/EffectsSource`
- Compilation: `mgfxc` matching the MonoGame runtime version (MonoGameOGL profile)
- Output: `Source/Nursia/EffectsSource/MonoGameOGL/bin/BlinnPhong.efb`
- Embedded resource: `Nursia.MonoGame.csproj` embeds `EffectsSource/MonoGameOGL/bin/*.efb` with
  logical name `Resources.Effects.<file name>`
- Runtime loading: `AssetManager.CreateResourceAssetManager(assembly, "Resources.Effects", false)`,
  then `LoadEffect(Nrs.GraphicsDevice, "BlinnPhong.efb")`

Rebuild the effects with:

```sh
efscriptgen Source/Nursia/EffectsSource
Source/Nursia/EffectsSource/MonoGameOGL/compile_all.bat
```
