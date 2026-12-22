# Effects

Effects derive from `Nursia.Effects.BaseEffect`, which derives from
`Microsoft.Xna.Framework.Graphics.Effect` and exposes optional graphics state overrides. Optional
engine interfaces let the renderer configure effects without requiring specific properties on
each implementation.

## BaseEffect

`Nursia.Effects.BaseEffect` is the abstract base class for Nursia effects. It adds nullable
graphics state properties; `Renderer` applies a state for the draw when non-null and restores
the previous state afterward:

| Property | Description |
| --- | --- |
| `BlendState? BlendState` | Optional blend state |
| `DepthStencilState? DepthStencilState` | Optional depth-stencil state |
| `RasterizerState? RasterizerState` | Optional rasterizer state |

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
support direct lighting. `Renderer` sets these properties from `RenderEnvironment` on effects
implementing the interface:

| Member | Description |
| --- | --- |
| `Vector3 AmbientLightColor` | Ambient light color |
| `Vector3 LightDirection` | Direction the directional light travels; normalized automatically |
| `Vector3 LightColor` | Diffuse color of the directional light |

## IEffectFog

Effects that support fog implement `Microsoft.Xna.Framework.Graphics.IEffectFog`. `Renderer`
sets these properties from `RenderEnvironment`:

| Member | Description |
| --- | --- |
| `Vector3 FogColor` | Color of the fog |
| `bool FogEnabled` | Whether fog is enabled |
| `float FogEnd` | Distance from the camera at which fogging is fully applied |
| `float FogStart` | Distance from the camera at which fogging begins |

Fog is linear based on camera distance and blends toward `FogColor` between `FogStart` and
`FogEnd`. If `FogStart` equals `FogEnd`, everything is fully fogged.

## IEffectScreenBuffer

`Nursia.Effects.IEffectScreenBuffer` marks an effect that needs the opaque scene color copy.
The renderer queues these effects in the screen-buffer list and renders them after the opaque
scene has been rendered and copied:

| Member | Description |
| --- | --- |
| `Texture2D? ScreenBuffer` | Screen-space copy of the opaque scene |

## IEffectDepthBuffer

`Nursia.Effects.IEffectDepthBuffer` signals that the renderer must produce the scene depth buffer
for the effect:

| Member | Description |
| --- | --- |
| `Texture2D? DepthBuffer` | Projected-depth texture of the opaque scene |

## EffectVariant

`Nursia.Effects.EffectVariant` selects which shader variant an effect loads:

| Value | Description |
| --- | --- |
| `Default` | Static meshes |
| `Skinned` | Skinned meshes with bone matrices |
| `Instanced` | Instanced meshes with per-instance transform stream |

## IEffectSkinning

`Nursia.Effects.IEffectSkinning` exposes skinning support for effects that can render skinned
meshes:

| Member | Description |
| --- | --- |
| `bool IsSkinned` | Whether the effect was loaded for skinned meshes |
| `Matrix[]? SkinTransforms` | Bone transforms used to skin the mesh |

Skinned effects accept up to `Nrs.Constants.MaximumBones` (72) bone transforms. The renderer sets
`SkinTransforms` for skinned mesh parts and requires the effect's `IsSkinned` to match whether
the part has skinning data.

## IEffectInstancing

`Nursia.Effects.IEffectInstancing` exposes instancing support for effects that can render
instanced mesh parts:

| Member | Description |
| --- | --- |
| `bool IsInstanced` | Whether the effect was loaded for instanced meshes |

The renderer requires `IsInstanced` to be `true` for `EnqueueInstancedPart` and rejects instanced
effects in non-instanced `EnqueuePart`. Instanced shaders read a per-instance transform from the
`BLENDWEIGHT` vertex stream and apply it before the effect's `World` transform; fog for instanced
variants is computed from the world-space position using the view matrix.

## BlinnPhongEffect

`Nursia.Effects.BlinnPhongEffect` implements `IEffectTransforms2`, `IEffectDirectLight`,
`IEffectFog`, `IEffectSkinning`, and `IEffectInstancing`. It is a Blinn-Phong effect for meshes
and tracks dirty flags so parameter values are pushed to the shader only when changed. Use
`new BlinnPhongEffect()` for static meshes, `new BlinnPhongEffect(EffectVariant.Skinned)` for
skinned meshes, and `new BlinnPhongEffect(EffectVariant.Instanced)` for instanced meshes.

| Property | Description |
| --- | --- |
| `Variant` | `EffectVariant` loaded by the effect |
| `IsSkinned` | Whether the effect was loaded for skinned meshes |
| `IsInstanced` | Whether the effect was loaded for instanced meshes |
| `SkinTransforms` | Bone transforms uploaded to the skinned shader |
| `DiffuseTexture` | Diffuse texture; multiplied with `DiffuseColor`, white when `null` |
| `DiffuseColor` | Diffuse color of the rendered geometry |
| `SpecularColor` | Specular color of the rendered geometry |
| `SpecularPower` | Blinn-Phong specular power |
| `LightDirection` | Direction the directional light travels; normalized automatically |
| `LightColor` | Diffuse color of the directional light |
| `AmbientLightColor` | Ambient light color |
| `FogEnabled` | Whether fog is enabled |
| `FogStart` | Distance from the camera at which fogging begins |
| `FogEnd` | Distance from the camera at which fogging is fully applied |
| `FogColor` | Color of the fog |

The effect always computes directional Blinn-Phong lighting. The skinned variant adds
`BLENDWEIGHT`/`BLENDINDICES` vertex inputs and applies the weighted bone matrices before the
world transform. The instanced variant adds a per-instance `float4x3` `BLENDWEIGHT` input and a
`ViewProjection` uniform, applying the instance matrix before the world transform.

## UnlitEffect

`Nursia.Effects.UnlitEffect` implements `IEffectTransforms`, `IEffectFog`, `IEffectSkinning`, and
`IEffectInstancing` and renders meshes without lighting. Use `new UnlitEffect()` for static
meshes, `new UnlitEffect(EffectVariant.Skinned)` for skinned meshes, and
`new UnlitEffect(EffectVariant.Instanced)` for instanced meshes.

| Property | Description |
| --- | --- |
| `Variant` | `EffectVariant` loaded by the effect |
| `IsSkinned` | Whether the effect was loaded for skinned meshes |
| `IsInstanced` | Whether the effect was loaded for instanced meshes |
| `SkinTransforms` | Bone transforms uploaded to the skinned shader |
| `DiffuseTexture` | Diffuse texture; multiplied with `DiffuseColor`, white when `null` |
| `DiffuseColor` | Diffuse color of the rendered geometry |
| `FogEnabled` | Whether fog is enabled |
| `FogStart` | Distance from the camera at which fogging begins |
| `FogEnd` | Distance from the camera at which fogging is fully applied |
| `FogColor` | Color of the fog |

## TerrainEffect

`Nursia.Effects.TerrainEffect` implements `IEffectTransforms`, `IEffectDirectLight`, and
`IEffectFog`. It renders terrain with up to `TerrainEffect.MaxLayers` (4) paint textures
weighted by a single splat texture, plus directional lighting and fog.

The effect accepts 5 textures: 4 paint textures (`SetLayer`) and `SplatTexture`. Each paint
layer also has a `Vector2` repeat, a `Vector4` blend mask, and a `Vector4` color tint; the layer
weight is the dot product of the sampled splat RGBA channels and the blend mask.

Layers are configured with `SetLayer(int index, Texture2D? texture, Vector2 repeat, Vector4 blendMask, Vector4 tint)`:

| Parameter | Description |
| --- | --- |
| `index` | Paint layer index from 0 to 3 |
| `texture` | Paint texture; white when `null` |
| `repeat` | Texture repeat count across the terrain |
| `blendMask` | Mask dotted with the splat RGBA channels to produce the layer weight |
| `tint` | Color tint multiplied with the paint texture |

`SplatTexture` is the single splat map whose RGBA channels determine the weights of the 4
paint layers. When `null`, a white texture is used. For example, the red channel weight uses
`BlendMask = new Vector4(1, 0, 0, 0)`.

## SkyEffect

`Nursia.Effects.SkyEffect` renders the procedural sky as a full-screen pass. It reconstructs
camera view rays from the inverse view-projection matrix and shades a zenith-to-horizon
gradient, horizon haze, sun halo, and sun disc:

| Property | Description |
| --- | --- |
| `InverseViewProjection` | Inverse of the camera's view-projection matrix |
| `CameraPosition` | World-space camera position |
| `SunDirection` | Direction toward the sun; normalized automatically |
| `SunColor` | Color of the sun |
| `ZenithColor` | Sky color at the zenith |
| `HorizonColor` | Sky color at the horizon |
| `GroundColor` | Sky color below the horizon |
| `SunSize` | Angular radius of the sun disc in radians |
| `AtmosphereStrength` | Strength of atmospheric haze and sun glow |

`Renderer` configures the effect from `RenderEnvironment`.

## FxaaEffect

`Nursia.Effects.FxaaEffect` is a full-screen FXAA post-processing effect. When
`Nrs.GraphicsSettings.FxaaEnabled` is true, `Renderer` presents the composed frame through this
effect:

| Property | Description |
| --- | --- |
| `SourceTexture` | Source image sampled by the effect |
| `InverseResolution` | Texel size of the source image |

## WaterEffect

`Nursia.Effects.WaterEffect` implements `IEffectTransforms2`, `IEffectDirectLight`,
`IEffectScreenBuffer`, and `IEffectDepthBuffer`. It renders water with animated normal-map
ripple normals, Schlick Fresnel sky reflection, sun specular highlighting, depth-based shoreline
alpha, murkiness, and screen-map refraction.

`WaterEffect` uses two embedded normal maps (`Lake` and `Ocean`) selected through
`WaterSettings`. The effect is configured by `WaterNode` using the node's `WaterSettings`, the
camera near/far planes, and the frame's sky colors and light:

| Property | Description |
| --- | --- |
| `World`, `View`, `Projection` | Surface transforms; `ViewProjection` is derived from view and projection |
| `CameraPosition` | World-space camera position |
| `LightDirection` | Direction the direct light travels; sun direction is its opposite |
| `LightColor` | Color of the sun |
| `SkyHorizonColor` | Sky color at the horizon used for reflection |
| `SkyZenithColor` | Sky color at the zenith used for reflection |
| `Time` | Elapsed animation time in seconds |
| `EdgeFactor` | Water depth over which the shoreline fades from transparent to opaque |
| `NearPlane`, `FarPlane` | Camera clip planes used to linearize scene depth |
| `ScreenBuffer` | Opaque scene color copy for refraction |
| `DepthBuffer` | Projected-depth texture from the scene depth pass |

## Effect build pipeline

Effect sources live in `Source/Nursia/EffectsSource/`:

- `BlinnPhong.fx`
- `Blit.fx`
- `Depth.fx`
- `DepthView.fx`
- `Fxaa.fx`
- `Sky.fx`
- `Terrain.fx`
- `Unlit.fx`
- `Water.fx`

Shared shader constants live in `Source/Nursia/EffectsSource/Include/Constants.fxh`; shaders
include it for values such as `MAX_BONES` (matching `Nrs.Constants.MaximumBones`) and
`SKY_GRADIENT_EXPONENT`. It uses the `.fxh` extension so `efscriptgen` does not compile it as a
standalone effect.

Shader variants are declared by sibling `.xml` files, for example `BlinnPhong.xml`,
`Depth.xml`, and `Unlit.xml`:

```xml
<Root>
	<MultiCompile>SKINNED;INSTANCED;_</MultiCompile>
</Root>
```

Each `MultiCompile` level produces alternatives separated by `;`; `_` is the no-define variant.
The `SKINNED` define compiles a variant with bone skinning, the `INSTANCED` define compiles a
variant with per-instance transforms, and XNAssets selects them at runtime from the matching
define dictionary or `EffectVariant`.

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
mgfxc Source/Nursia/EffectsSource/BlinnPhong.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/BlinnPhong_SKINNED.efb /Profile:OpenGL /Defines:SKINNED
mgfxc Source/Nursia/EffectsSource/BlinnPhong.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/BlinnPhong_INSTANCED.efb /Profile:OpenGL /Defines:INSTANCED
mgfxc Source/Nursia/EffectsSource/Blit.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Blit.efb /Profile:OpenGL
mgfxc Source/Nursia/EffectsSource/Depth.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Depth.efb /Profile:OpenGL
mgfxc Source/Nursia/EffectsSource/Depth.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Depth_SKINNED.efb /Profile:OpenGL /Defines:SKINNED
mgfxc Source/Nursia/EffectsSource/Depth.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Depth_INSTANCED.efb /Profile:OpenGL /Defines:INSTANCED
mgfxc Source/Nursia/EffectsSource/DepthView.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/DepthView.efb /Profile:OpenGL
mgfxc Source/Nursia/EffectsSource/Fxaa.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Fxaa.efb /Profile:OpenGL
mgfxc Source/Nursia/EffectsSource/Sky.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Sky.efb /Profile:OpenGL
mgfxc Source/Nursia/EffectsSource/Terrain.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Terrain.efb /Profile:OpenGL
mgfxc Source/Nursia/EffectsSource/Unlit.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Unlit.efb /Profile:OpenGL
mgfxc Source/Nursia/EffectsSource/Unlit.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Unlit_SKINNED.efb /Profile:OpenGL /Defines:SKINNED
mgfxc Source/Nursia/EffectsSource/Unlit.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Unlit_INSTANCED.efb /Profile:OpenGL /Defines:INSTANCED
mgfxc Source/Nursia/EffectsSource/Water.fx Source/Nursia/EffectsSource/MonoGameOGL/bin/Water.efb /Profile:OpenGL
```

### Runtime loading

- `Nursia.MonoGame.csproj` embeds `EffectsSource/MonoGameOGL/bin/*.efb` as resources with logical
  name `Resources.Effects.<file name>`.
- Effects are loaded at runtime through XNAssets:
  `AssetManager.CreateResourceAssetManager(assembly, "Resources.Effects", false)`, then
  `LoadEffect(Nrs.GraphicsDevice, "BlinnPhong.efb")`, `"Fxaa.efb"`, `"Sky.efb"`,
  `"Terrain.efb"`, `"Unlit.efb"`, or `"Water.efb"`. Internal `Depth.efb`, `DepthView.efb`, and
  `Blit.efb` support effects are also embedded for the water and debug rendering pipelines.
- Passing preprocessor defines to `LoadEffect` selects a variant. For example,
  `LoadEffect(Nrs.GraphicsDevice, "BlinnPhong.efb", new Dictionary<string, string> { ["SKINNED"] = "1" })`
  loads `BlinnPhong_SKINNED.efb`, while `["INSTANCED"] = "1"` loads `BlinnPhong_INSTANCED.efb`.
  `BlinnPhongEffect(EffectVariant.Skinned)`, `BlinnPhongEffect(EffectVariant.Instanced)`, and
  the matching `UnlitEffect` constructors use this mechanism, and the depth pass uses the
  matching `Depth_SKINNED.efb` and `Depth_INSTANCED.efb` variants.
- Water normal map textures are embedded under `Resources.Textures.water_lake_normal.png`
  and `Resources.Textures.water_ocean_normal.png`.

Build the effects before running the sample or tests.
