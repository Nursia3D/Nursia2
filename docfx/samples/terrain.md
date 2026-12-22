# Terrain Sample

`Samples/Terrain` renders a 4 km × 4 km procedural height-field terrain with four paint texture
layers blended by a height/slope-based splat texture, LOD patches, vertical skirts, directional
lighting, and fog. A Myra debug overlay shows FPS, time, camera position and angles, camera
mode, draw calls, and triangle count. The `Terrain LODs` checkbox toggles
`Nrs.Debug.ShowTerrainLods`, tinting each terrain patch according to its selected LOD.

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

## Command line arguments

- `--camera X,Y,Z,Yaw,Pitch,Roll` — set the initial camera position in world units and angles
  in degrees, for example `--camera 0,880,1900,0,-21.8,0`
- `--screenshot <path>` — render, save a PNG, and exit
- `--frame <n>` — choose the zero-based screenshot frame (default `10`)
- `--terrain-lods` — enable terrain LOD coloring (`Nrs.Debug.ShowTerrainLods`)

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
