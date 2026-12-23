# Getting Started

## Prerequisites

Nursia compiles its shaders from source. Install the effect tools once:

```sh
dotnet tool install --global efscriptgen
# Use the MonoGame.Framework.DesktopGL version from Directory.Packages.props.
dotnet tool install --global dotnet-mgfxc --version <monoGameVersion>
```

## Build and test

Build the effects first (see [Effects](graphics/effects.md#effect-build-pipeline)):

```sh
efscriptgen Source/Nursia/EffectsSource
Source/Nursia/EffectsSource/MonoGameOGL/compile_all.bat
dotnet build Source/Nursia.MonoGame.sln
dotnet test Source/Nursia.MonoGame.sln
```

## Run the Primitives sample

```sh
dotnet run --project Samples/Primitives/Primitives.MonoGame.csproj
```

Controls:

| Input | Action |
| --- | --- |
| `W`, `A`, `S`, `D` | Move along the camera's forward and right directions |
| `Q`, `E` | Move down and up |
| `Z`, `C` | Roll the camera |
| Left mouse drag | Look around (yaw and pitch) |
| `Esc` | Exit |

### Capture a screenshot

The Primitives sample can render, save a PNG and exit:

```sh
dotnet run --project Samples/Primitives/Primitives.MonoGame.csproj -- --screenshot docfx/images/samples-primitives.png
```

Use `--frame <n>` to choose which zero-based frame is captured (default `10`).

## Run the Terrain sample

```sh
dotnet run --project Samples/Terrain/Terrain.MonoGame.csproj
```

See [Terrain Sample](samples/terrain.md) for details and screenshot mode.

## Run the Character sample

```sh
dotnet run --project Samples/Character/Character.MonoGame.csproj
```

The Character sample loads the Mixamo character and sword models, renders the skinned character
and bone-attached sword through `ModelNode`, drives idle, run, jump, draw, sheath, and slash
clips with `AnimationController`, and shows controls, stats, and animation-tree Myra panels.

Controls:

| Input | Action |
| --- | --- |
| `W`, `A`, `S`, `D` | Move the character relative to its facing |
| `Space` | Jump |
| `R` | Draw or sheathe the sword |
| Left click | Slash with the drawn sword |
| Mouse | Turn the character and pitch the camera |
| `Escape` | Toggle mouse lock |

See [Character Sample](samples/character.md) for details and screenshot mode.

## Run the Racing sample

```sh
dotnet run --project Samples/RacingGame/RacingGame.MonoGame.csproj
```

The Racing sample builds a procedural race track around a lake, renders a dense instanced forest
of tall pine and broadleaf trees, and races five AI opponents against a BepuPhysics2 vehicle with
car-to-car collision, a marked start line and countdown, chase camera, lap timing, and Myra debug
controls. See [Racing Sample](samples/racing.md) for controls, command line arguments, and
screenshot mode.

## Global access with Nrs

Assign `Nrs.Game` before using Nursia:

```csharp
using Nursia;

public sealed class MyGame : Game
{
	public MyGame()
	{
		Nrs.Game = this;
	}
}
```

`Nrs.Game` then returns the running game and `Nrs.GraphicsDevice` returns `Game.GraphicsDevice`.
Accessing either property before assigning `Nrs.Game` throws `InvalidOperationException`.

All Nursia code obtains the graphics device through `Nrs.GraphicsDevice`, so set `Nrs.Game`
before creating a `Renderer` or using primitive nodes.

Global graphics options live on `Nrs.GraphicsSettings`; for example,
`Nrs.GraphicsSettings.FxaaEnabled` enables FXAA post-processing (enabled by default).

## Using Nursia in a MonoGame project

Reference `Source/Nursia/Nursia.MonoGame.csproj` and add a MonoGame backend package to your
application, such as `MonoGame.Framework.DesktopGL`. Nursia marks its own MonoGame reference
with `PrivateAssets="all"`, so it does not force a backend on consumers.

```csharp
using Nursia.Graphics;
using Nursia.SceneGraph;

var renderer = new Renderer();
var camera = new Camera
{
	Position = new Vector3(0f, 2f, 6f),
	AspectRatio = GraphicsDevice.Viewport.AspectRatio
};
var environment = RenderEnvironment.Default;
var scene = new Scene
{
	Environment = environment
};
```

In your draw loop:

```csharp
camera.AspectRatio = GraphicsDevice.Viewport.AspectRatio;

renderer.Begin(camera, scene.Environment);
try
{
	renderer.Clear(Color.Black);
	scene.Render(renderer);
}
finally
{
	renderer.End();
}
```
