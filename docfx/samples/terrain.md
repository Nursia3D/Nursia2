# Terrain Sample

`Samples/Terrain` renders a procedural height-field terrain with three blended texture layers,
LOD patches, vertical skirts, directional lighting, and fog.

![Terrain sample](../images/samples-terrain.png)

## Run

```sh
dotnet run --project Samples/Terrain/Terrain.MonoGame.csproj
```

## Controls

- `WASD`: move
- `Q` / `E`: down / up
- `Z` / `C`: roll
- Left mouse drag: look
- `Esc`: exit

## Screenshot mode

```sh
dotnet run --project Samples/Terrain/Terrain.MonoGame.csproj -- --screenshot docfx/images/samples-terrain.png --frame 10
```

`--screenshot <path>` renders the requested frame, saves it as a PNG and exits.
`--frame <n>` selects the zero-based frame index to capture (default `10`).
