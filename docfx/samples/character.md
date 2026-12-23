# Character Sample

`Samples/Character` is a third-person character sample ported from DigitalRiseModel. It drives an
animated skinned character across a flat wireframe field with WASD movement, mouse turning, a
jump, and a chase camera. Movement switches between the `Idle` and `Run` clips, `R` draws or
sheathes the sword while switching to the greatsword clips, and a left click slashes with the
drawn sword.

![Character sample](../images/samples-character.png)

## What it shows

- Loading a skinned glTF character and a static sword model with
  `AssetManager.LoadDrModel`
- Rendering the skinned character with `ModelNode`, automatically creating skinned materials from
  its glTF materials
- Rendering the wireframe field with `ModelNode` and an automatically created unlit material
- Mounting the sword on `mixamorig:Spine` while sheathed and `mixamorig:RightHand` while drawn
  using `ModelNode` bone attachments, with its material texture applied automatically
- Driving `Idle`, `Run`, `JumpStart`, `JumpEnd`, `IdleGreatSword`, `RunGreatSword`,
  `DrawGreatSword`, and `SlashGreatSword` clips with `AnimationController`, crossfading between
  locomotion and playing the jump, weapon, and slash clips
- Layering drawing, sheathing, and slashing over locomotion with an animation tree
  (`AnimationBlendNode` + `AnimationBlendLayer`): each action owns the upper body and the run
  or idle clip loops underneath it, so the character can act while moving and settle back to
  idle without interrupting the action
- Building the field with `MeshPrimitives.CreatePlaneLines` and rendering the sample through
  `Nursia.SceneGraph.Scene` and `Nursia.Graphics.Renderer`
- Applying the character's position and facing to the root bone after the controller samples
  the clip, so movement and animation compose
- Myra controls, stats, and animation-tree panels; the stats panel includes `Wireframe`,
  `Show Bounding Spheres`, `FXAA`, and `Render Type` debug controls, and the tree panel is built
  in code with a `TreeView` (MyraPad cannot create one), showing each clip or blend row with a
  progress bar

## Run

```sh
dotnet run --project Samples/Character/Character.MonoGame.csproj
```

## Controls

- `W`, `A`, `S`, `D`: move the character relative to its facing
- `Space`: jump
- `R`: draw or sheathe the sword; works while moving
- `Left click`: slash with the drawn sword; works while moving
- Mouse: turn the character and pitch the camera; the cursor is re-centred while locked
- `Escape`: toggle mouse lock
- Close the window to exit

The camera always sits behind the character's back. The sample starts with the mouse locked so
the camera responds immediately.

## Command line arguments

- `--screenshot <path>` — render, save a PNG, and exit
- `--frame <n>` — choose the zero-based screenshot frame (default `10`)
- `--yaw <radians>` — set the initial character facing angle
- `--pitch <radians>` — set the initial camera pitch
- `--distance <scale>` — set the initial camera distance
- `--fxaa` / `--no-fxaa` — enable/disable FXAA (`Nrs.GraphicsSettings.FxaaEnabled`,
  enabled by default)
- `--render-type normal|depth-buffer|screen-buffer` — select the debug render view
  (`Nrs.Debug.RenderType`)
- `--depth-buffer` — shorthand for `--render-type depth-buffer`
- `--screen-buffer` — shorthand for `--render-type screen-buffer`
- `--wireframe` — enable wireframe rendering (`Nrs.Debug.Wireframe`)
- `--show-bounding-spheres` — draw bounding spheres (`Nrs.Debug.ShowBoundingSpheres`)
- `--help`, `-h` — print usage

## Code map

| File | Purpose |
| --- | --- |
| `CharacterGame.cs` | Game lifecycle, input dispatch, scene setup, camera hookup, Myra UI, and drawing |
| `CharacterController.cs` | Movement, jumping, weapon state, sword attachment, and root-bone transform |
| `CharacterAnimator.cs` | Animation controller, clip playback, and layered weapon action blends |
| `CharacterCamera.cs` | Third-person chase camera orbit, mouse pitch, and jump-height follow |
| `CommandLineOptions.cs` | CLI parsing for capture, camera, debug, and graphics options |
| `UI/ControlsPanel.xmmp` | Myra controls overlay |
| `UI/StatsPanel.xmmp` | Myra stats overlay |
| `UI/TreePanel.xmmp`, `UI/TreePanel.cs` | Animation-tree overlay; rows are built in code |
| `Assets/mixamo.gltf`, `Assets/mixamo.bin` | Character model and animation clips |
| `Assets/sword.gltf`, `Assets/sword.bin` | Procedurally generated sword model with blade, guard, and grip materials |

## Screenshot mode

```sh
dotnet run --project Samples/Character/Character.MonoGame.csproj -- --screenshot docfx/images/samples-character.png --frame 10
```

`--screenshot <path>` renders the requested frame, saves it as a PNG and exits.
`--frame <n>` selects the zero-based frame index to capture (default `10`).

## Model sources

The character model is from [Mixamo](https://www.mixamo.com/). The sword model is generated
procedurally for this sample with Blender. See
`Samples/Character/Assets/mixamoSource.md` and `Samples/Character/Assets/swordSource.md`.
