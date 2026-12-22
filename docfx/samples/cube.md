# Cube Sample

`Samples/Cube` renders a rotating, lit cube using `MeshPrimitives.CreateBox`, `Nursia.Graphics.Camera`
and `Nursia.Graphics.Renderer`.

![Cube sample](../images/samples-cube.png)

## Run

```sh
dotnet run --project Samples/Cube/Cube.MonoGame.csproj
```

## Controls

See [Getting Started](../getting-started.md#run-the-cube-sample).

## Screenshot mode

```sh
dotnet run --project Samples/Cube/Cube.MonoGame.csproj -- --screenshot docfx/images/samples-cube.png --frame 10
```

`--screenshot <path>` renders the requested frame, saves it as a PNG and exits.
`--frame <n>` selects the zero-based frame index to capture (default `10`).
