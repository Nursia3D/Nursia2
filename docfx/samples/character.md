# Character Sample

`Samples/Character` loads the Mixamo `mixamo.gltf` model, creates a `DrModelInstance`, plays the
`Idle` animation clip, and renders the skinned character through `ModelNode` with a skinned
`BlinnPhongEffect`. A ground plane rendered with a static `BlinnPhongEffect` provides context.

![Character sample](../images/samples-character.png)

## What it shows

- Loading a skinned glTF model with `AssetManager.LoadDrModel`
- Creating a `DrModelInstance` and driving bone poses with `AnimationController`
- Rendering the model with `ModelNode` and a skinned effect variant
- Rendering mixed skinned and static parts in the same scene

## Run

```sh
dotnet run --project Samples/Character/Character.MonoGame.csproj
```

## Controls

- `WASD`: move
- `Q` / `E`: down / up
- `Z` / `C`: roll
- Left mouse drag: look
- `Esc`: exit

## Command line arguments

- `--screenshot <path>` — render, save a PNG, and exit
- `--frame <n>` — choose the zero-based screenshot frame (default `10`)
- `--fxaa` / `--no-fxaa` — enable/disable FXAA (`Nrs.GraphicsSettings.FxaaEnabled`,
  enabled by default)
- `--render-type normal|depth-buffer|screen-buffer` — select the debug render view
  (`Nrs.Debug.RenderType`)
- `--depth-buffer` — shorthand for `--render-type depth-buffer`
- `--screen-buffer` — shorthand for `--render-type screen-buffer`
- `--wireframe` — enable wireframe rendering (`Nrs.Debug.Wireframe`)
- `--show-bounding-spheres` — draw bounding spheres (`Nrs.Debug.ShowBoundingSpheres`)

## Screenshot mode

```sh
dotnet run --project Samples/Character/Character.MonoGame.csproj -- --screenshot docfx/images/samples-character.png --frame 10
```

`--screenshot <path>` renders the requested frame, saves it as a PNG and exits.
`--frame <n>` selects the zero-based frame index to capture (default `10`).

## Model source

The character model is from [Mixamo](https://www.mixamo.com/). See
`Samples/Character/Assets/mixamoSource.md`.
