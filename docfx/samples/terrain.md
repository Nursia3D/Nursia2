# Terrain Sample

`Samples/Terrain` renders a 4 km × 4 km procedural height-field terrain with four paint texture
layers blended by a height/slope-based splat texture, LOD patches, vertical skirts, directional
lighting, and fog. A Myra debug overlay shows FPS, time, camera position and angles, camera
mode, draw calls, and triangle count.

![Terrain sample](../images/samples-terrain.png)

## Debug overlay

The overlay is defined in `Samples/Terrain/UI/DebugOverlay.xmmp` and exported with `myra-export`:

```sh
myra-export Samples/Terrain/UI/DebugOverlay.xmmp
```

Export generates `DebugOverlay.Generated.cs` and the user-editable `DebugOverlay.cs`. If
`DebugOverlay.cs` already exists it is not overwritten. Fields are private and are populated
from the `.xmmp` via `FieldsVisibility="Private"`.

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
