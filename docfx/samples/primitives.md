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

## Screenshot mode

```sh
dotnet run --project Samples/Primitives/Primitives.MonoGame.csproj -- --screenshot docfx/images/samples-primitives.png --frame 10
```

`--screenshot <path>` renders the requested frame, saves it as a PNG and exits.
`--frame <n>` selects the zero-based frame index to capture (default `10`).
