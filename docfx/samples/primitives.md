# Primitives Sample

`Samples/Primitives` renders a 4x4 grid of randomly generated primitives covering every
built-in primitive type with random sizes, rotations, and colors.

![Primitives sample](../images/samples-primitives.png)

## Run

```sh
dotnet run --project Samples/Primitives/Primitives.MonoGame.csproj
```

## Controls

See [Getting Started](../getting-started.md#run-the-primitives-sample).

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
dotnet run --project Samples/Primitives/Primitives.MonoGame.csproj -- --screenshot docfx/images/samples-primitives.png --frame 10
```

`--screenshot <path>` renders the requested frame, saves it as a PNG and exits.
`--frame <n>` selects the zero-based frame index to capture (default `10`).
