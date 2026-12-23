# AGENTS.md

Guidance for AI agents working on Nursia.

## What this is

Nursia is a lightweight 3D rendering engine for MonoGame. **Scope constraint: rendering only.** Do not add physics, audio, input, asset pipelines, ECS/gameplay, networking, or any other non-rendering subsystem unless explicitly asked.

## Tech stack

- C# 12
- .NET 8
- MonoGame
- DigitalRiseModel — 3D modelling library
- XNAssets — asset loading (transitive dependency of DigitalRiseModel)
- escriptgen — shader generation

## Repository layout

```
docfx/                  docfx documentation
Samples/                one sample per subfolder
Licenses/               third-party software and asset licenses (*.md)
Source/
  Nursia/               engine source + Nursia.MonoGame.csproj
    Graphics/           low-level rendering (namespace Nursia.Graphics)
    Effects/            effect classes (namespace Nursia.Effects)
      Utility/          full-screen utility effects used only by Renderer
    Materials/          material classes (namespace Nursia.Materials)
    EffectsSource/      effect shaders, variants, and Include/ shared constants; build outputs are ignored
    Resources/          embedded engine textures (water normal maps)
    SceneGraph/         scene graph hierarchy (namespace Nursia.SceneGraph)
      Primitives/       built-in primitive nodes (namespace Nursia.SceneGraph.Primitives)
      Landscape/        terrain classes (namespace Nursia.SceneGraph.Landscape)
      Water/            water surface classes (namespace Nursia.SceneGraph.Water)
  Nursia.Tests/         xUnit tests
  Nursia.MonoGame.sln   solution
README.md
AGENTS.md
Directory.Packages.props  central NuGet package versions
```

## Rules

### Documentation

- Keep `README.md` minimalistic. All detailed documentation belongs in `docfx/`.
- Update the documentation in `docfx/` after each change.
- `README.md` must contain a concise list of engine features; keep it updated when features are
  added or removed.
- `README.md` must contain a code metrics table: code size and LoC, per project and total.
- `README.md` must contain 1–2 screenshots of the samples. Refresh them periodically. Screenshots live in `docfx/images/`.
- Update the metrics table whenever code is added or removed.

### Licenses

- All third-party software and asset licenses go in `Licenses/`.
- `Licenses/libraries.md` lists libraries with links and license abbreviations.
- `Licenses/assets.md` lists assets with links and license abbreviations.
- When adding a dependency, asset, or sample, update the corresponding table.

### Code

- Follow C# 12 and .NET 8 idioms; match existing patterns and naming conventions.
- Centralize NuGet package versions in `Directory.Packages.props`; do not put `Version` attributes
  on `PackageReference` items.
- Keep the engine rendering-only.
- Low-level rendering code belongs in `Source/Nursia/Graphics/` (namespace `Nursia.Graphics`).
- Use `Nrs.GraphicsDevice` instead of accepting or storing a `GraphicsDevice` parameter.
- Use `Nrs.GraphicsDevice` and `Nrs.Game` as the source of global graphics/game state; do not add duplicate static fields that mirror them.
- Add xUnit tests in `Source/Nursia.Tests/` for testable engine logic.
- Do not leave the build or tests broken.

### Samples

- Myra UI is defined in `.xmmp` files and exported to C# with `myra-export <file.xmmp>`.
- The generated `*.Generated.cs` designer file is always regenerated; put manual code in the
  matching `*.cs` partial file, which `myra-export` does not overwrite if it already exists.
- Myra exported fields must be private (`FieldsVisibility="Private"` in the `.xmmp`).

### Effects

- Effect source code lives in `Source/Nursia/EffectsSource/*.fx`.
- Shared shader constants live in `Source/Nursia/EffectsSource/Include/Constants.fxh`.
- Effect variants are declared with sibling `.xml` files (for example `BlinnPhong.xml`) and loaded
  with matching preprocessor defines.
- Compiled effect binaries and generated build scripts are not committed; they are ignored by
  git via `Source/Nursia/EffectsSource/*/`.
- Build effects locally with `efscriptgen Source/Nursia/EffectsSource`, then `mgfxc` matching the
  MonoGame runtime version (MonoGameOGL profile). Documented in `docfx/graphics/effects.md`.
- `Nursia.MonoGame.csproj` embeds `EffectsSource/MonoGameOGL/bin/*.efb` as resources, loaded
  through XNAssets at runtime.

## Build and test

Build effects first (see `docfx/graphics/effects.md#effect-build-pipeline`):

```sh
efscriptgen Source/Nursia/EffectsSource
Source/Nursia/EffectsSource/MonoGameOGL/compile_all.bat
```

Then build and test:

```sh
dotnet build Source/Nursia.MonoGame.sln
dotnet test Source/Nursia.MonoGame.sln
```
