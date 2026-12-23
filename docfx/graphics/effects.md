# Effects and Materials

Effects derive from `Nursia.Effects.BaseEffect`, which derives from
`Microsoft.Xna.Framework.Graphics.Effect` and exposes optional graphics state overrides.
`Renderer` accepts `Nursia.Materials.IMaterial` for each mesh part and resolves the material's
effect for the required `EffectVariant`. It passes effect-level `EffectParameters`, instance-level
`InstanceParameters`, and material-level parameters before drawing.

## Materials

`Nursia.Materials.IMaterial` connects mesh rendering to effects:

| Member | Description |
| --- | --- |
| `MaterialFlags Flags` | Read-only renderer buffer requirements (`None`, `RequiresDepthBuffer`, `RequiresScreenBuffer`) |
| `BlendState? BlendState` | Optional blend state applied during visual draws |
| `DepthStencilState? DepthStencilState` | Optional depth-stencil state applied during visual draws |
| `RasterizerState? RasterizerState` | Optional rasterizer state applied during visual draws |
| `BaseEffect GetEffect(EffectVariant variant)` | Returns the effect for the requested shader variant |
| `void Apply(BaseEffect effect)` | Applies material-level parameters such as `DiffuseColor` to the effect |

Material classes derive from `Nursia.Materials.BaseMaterial`, which declares abstract `Flags` and
implements `BlendState`, `DepthStencilState`, and `RasterizerState`. They are lightweight
parameter holders without their own GPU resources. `GetEffect` returns a
shared effect per variant from an internal cache; renderer depth effects use the same cache, and
the cache is released when `Nrs.Game` changes, so many materials and draws reuse one effect and
every draw applies its material-level parameters through `Apply`. The
renderer resolves the visual effect with `GetEffect(variant)` before each visual pass, sorts
queued draws by `Effect.Id`, calls `SetEffectParameters` when the active effect changes,
calls `SetInstanceParameters` for each draw, and calls `IMaterial.Apply(effect)` for each visual
draw. Non-null material `BlendState`, `DepthStencilState`, and `RasterizerState` values override
the frame defaults for that visual draw and are restored afterward. Depth passes use the
renderer's depth effects instead of material effects and skip `Apply` and material states.

| Material | Effect | Material-level parameters |
| --- | --- | --- |
| `BlinnPhongMaterial` | `BlinnPhongEffect` for all variants | `DiffuseColor`, `DiffuseTexture`, `SpecularColor`, `SpecularPower` |
| `UnlitMaterial` | `UnlitEffect` for all variants | `DiffuseColor`, `DiffuseTexture` |
| `TerrainMaterial` | `TerrainEffect` (`Default` only) | `SplatTexture`, `Layers` |
| `WaterMaterial` | `WaterEffect` (`Default` only) | `Settings`, `Time`, sky colors, clip planes, `EdgeFactor` |
| `SkyMaterial` | `SkyEffect` (`Default` only) | Sky colors, sun, camera, and atmosphere parameters |

All materials also expose optional `BlendState`, `DepthStencilState`, and `RasterizerState`
properties.

## BaseEffect

`Nursia.Effects.BaseEffect` is the abstract base class for Nursia effects. It adds renderer
parameter binding methods and shader variant metadata:

| Property | Description |
| --- | --- |
| `int Id` | Auto-incrementing unique identifier assigned when the effect is created |
| `EffectVariant Variant` | Shader variant loaded by the effect (`Default`, `Skinned`, or `Instanced`) |

### Parameter methods

Before a pass, the renderer assigns each draw item's `Effect` through its draw item list and
sorts the list in place, without allocations, by `Effect.Id` to group draws that use the same
effect.

`BaseEffect.SetEffectParameters(EffectParameters parameters)` is abstract and is called when the
active effect id changes within a pass. `BaseEffect.SetInstanceParameters(InstanceParameters
parameters)` is abstract and is called before every draw. Each effect copies the values it uses
into its own properties or fields before drawing. Effects track dirty state with their own flags
enum and update shader parameters lazily in `OnApply`, following the pattern used by MonoGame
stock effects such as `BasicEffect`.

## EffectParameters

`Nursia.Effects.EffectParameters` holds the values shared by all draws using an effect during a
pass. Frame-wide values are filled once in `Renderer.Begin`; screen and depth buffers are set per
pass:

| Property | Description |
| --- | --- |
| `Matrix View` | Camera view matrix |
| `Matrix Projection` | Camera projection matrix |
| `Vector3 CameraPosition` | World-space position of the camera |
| `Vector3 LightDirection` | Direction the direct light travels |
| `Vector3 LightColor` | Diffuse color of the direct light |
| `Vector3 AmbientLightColor` | Ambient light color |
| `bool FogEnabled` | Whether fog is enabled |
| `float FogStart` | Distance from the camera at which fogging begins |
| `float FogEnd` | Distance from the camera at which fogging is fully applied |
| `Vector3 FogColor` | Color of the fog |
| `Texture2D? ScreenBuffer` | Opaque scene color copy for screen-buffer effects |
| `Texture2D? DepthBuffer` | Projected-depth texture for depth-buffer effects |

Fog is linear based on camera distance and blends toward `FogColor` between `FogStart` and
`FogEnd`. If `FogStart` equals `FogEnd`, everything is fully fogged.

## InstanceParameters

`Nursia.Effects.InstanceParameters` holds the values that can change for every draw call:

| Property | Description |
| --- | --- |
| `Matrix World` | World transform applied to geometry |
| `Matrix[]? SkinTransforms` | Bone transforms for a skinned mesh part, or `null` for static parts |

## Skinning and instancing

Skinned effects accept up to `Nrs.Constants.MaximumBones` (72) bone transforms. The renderer
requests `EffectVariant.Skinned` from the material for skinned mesh parts, requires the returned
effect's `Variant` to match, and passes the current bone transforms in
`InstanceParameters.SkinTransforms`. Instanced draws request `EffectVariant.Instanced` from the
material; the renderer requires the returned effect's `Variant` to match and rejects skinned
parts. Static parts request `EffectVariant.Default`. Instanced shaders read a per-instance
transform from the `BLENDWEIGHT` vertex stream and apply it before the effect's `World`
transform; fog for instanced variants is computed from the world-space position using the view
matrix.

## Screen and depth buffers

Materials whose `Flags` include `RequiresScreenBuffer` are queued in the screen-buffer list and
rendered after the opaque scene has been rendered and copied. Materials whose `Flags` include
`RequiresDepthBuffer` cause the renderer to produce the opaque scene depth pass. Both textures
are supplied through `EffectParameters.ScreenBuffer` and `EffectParameters.DepthBuffer`.

## EffectVariant

`Nursia.Effects.EffectVariant` selects which shader variant an effect loads:

| Value | Description |
| --- | --- |
| `Default` | Static meshes |
| `Skinned` | Skinned meshes with bone matrices |
| `Instanced` | Instanced meshes with per-instance transform stream |

## BlinnPhongEffect

`Nursia.Effects.BlinnPhongEffect` is a Blinn-Phong effect for meshes. It copies effect-level
values from `EffectParameters` and transform/skinning values from `InstanceParameters` and tracks
dirty flags so parameter values are pushed to the shader only when changed. Use
`new BlinnPhongEffect()` for static meshes, `new BlinnPhongEffect(EffectVariant.Skinned)` for
skinned meshes, and `new BlinnPhongEffect(EffectVariant.Instanced)` for instanced meshes.

| Property | Description |
| --- | --- |
| `Variant` | `EffectVariant` loaded by the effect |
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

`Nursia.Effects.UnlitEffect` renders meshes without lighting. It reads effect-level values from
`EffectParameters` and transform/skinning values from `InstanceParameters`. Use
`new UnlitEffect()` for static meshes, `new UnlitEffect(EffectVariant.Skinned)` for skinned
meshes, and `new UnlitEffect(EffectVariant.Instanced)` for instanced meshes.

| Property | Description |
| --- | --- |
| `Variant` | `EffectVariant` loaded by the effect |
| `SkinTransforms` | Bone transforms uploaded to the skinned shader |
| `DiffuseTexture` | Diffuse texture; multiplied with `DiffuseColor`, white when `null` |
| `DiffuseColor` | Diffuse color of the rendered geometry |
| `FogEnabled` | Whether fog is enabled |
| `FogStart` | Distance from the camera at which fogging begins |
| `FogEnd` | Distance from the camera at which fogging is fully applied |
| `FogColor` | Color of the fog |

## TerrainEffect

`Nursia.Effects.TerrainEffect` renders terrain with up to `TerrainEffect.MaxLayers` (4) paint
textures weighted by a single splat texture, plus directional lighting and fog. It reads
effect-level values from `EffectParameters` and the world transform from `InstanceParameters`.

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

`Nursia.Effects.FxaaEffect` is an internal full-screen FXAA post-processing effect implemented in
`Effects/Utility/` and deriving directly from `Effect`. When
`Nrs.GraphicsSettings.FxaaEnabled` is true, `Renderer` presents the composed frame through this
effect:

| Property | Description |
| --- | --- |
| `SourceTexture` | Source image sampled by the effect |
| `InverseResolution` | Texel size of the source image |

## WaterEffect

`Nursia.Effects.WaterEffect` renders water with animated normal-map ripple normals, Schlick
Fresnel sky reflection, sun specular highlighting, depth-based shoreline alpha, murkiness, and
screen-map refraction. Its material sets `MaterialFlags.RequiresScreenBuffer` and
`MaterialFlags.RequiresDepthBuffer`. `WaterEffect` reads effect-level values (including
screen/depth buffers) from `EffectParameters` and the world transform from
`InstanceParameters`.

`WaterMaterial` wraps `WaterEffect` and is configured by `WaterNode` from the node's
`WaterSettings`, animation `Time`, camera near/far planes, and the frame's sky colors.
`WaterEffect` uses two embedded normal maps (`Lake` and `Ocean`) selected through
`WaterSettings`, reads effect-level values (including screen/depth buffers) from
`EffectParameters`, and reads the world transform from `InstanceParameters`.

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
# Use the MonoGame.Framework.DesktopGL version from Directory.Packages.props.
dotnet tool install --global dotnet-mgfxc --version <monoGameVersion>
```

Use an `mgfxc` version matching the MonoGame runtime package version recorded in
`Directory.Packages.props`.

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
