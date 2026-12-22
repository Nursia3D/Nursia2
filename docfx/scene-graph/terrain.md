# Terrain

`Nursia.SceneGraph.Landscape` provides height-field terrain rendering adapted from
[GPlayEngine](https://github.com/fredakilla/GPlayEngine) (Apache-2.0). See the
[Terrain sample](../samples/terrain.md).

## HeightField

`HeightField` stores height values on a regular grid:

| Member | Description |
| --- | --- |
| `Columns`, `Rows` | Grid dimensions; both must be at least 2 |
| `this[int column, int row]` | Height at a grid cell |
| `GetHeight(float column, float row)` | Bilinearly interpolated height, clamped to bounds |

A `HeightField` can be initialized with dimensions or from a row-major `float[]`.

## TerrainLayer

`TerrainLayer` describes one texture layer of a terrain:

| Property | Description |
| --- | --- |
| `Texture` | Diffuse texture; white when `null` |
| `Repeat` | Texture repeat count across the terrain |
| `BlendTexture` | Blend map texture used to blend over the previous layer |
| `BlendChannel` | Blend map channel: 0 = R, 1 = G, 2 = B, 3 = A |

## TerrainPatch

`TerrainPatch` represents a partitioned section of the terrain. It exposes `Row`, `Column`,
`LevelCount`, `Bounds`, and `Dispose()`.

Geometry is generated lazily for the requested detail level and cached as
`DigitalRiseModel.DrModelMeshPart` objects. Each level is built from the height field with
computed vertex normals, terrain UVs, and optional vertical skirts. LOD selection uses a
screen-space area metric based on the current camera.

## TerrainNode

`TerrainNode` derives from `SceneNode` and renders a grid of terrain patches:

```csharp
public TerrainNode(
	HeightField heightField,
	Vector3 scale,
	int patchSize = 32,
	int detailLevels = 1,
	float skirtScale = 0f)
```

| Member | Description |
| --- | --- |
| `HeightField`, `Scale` | Terrain data and local scale |
| `PatchSize`, `DetailLevels`, `SkirtScale` | Geometry generation settings |
| `Patches` | Generated `TerrainPatch` list |
| `Bounds` | Local bounding box of the terrain |
| `Layers` | Texture layers applied to the terrain; at most 3 |
| `Effect` | `TerrainEffect` used to draw the terrain, created lazily if not assigned |
| `GetHeight(float x, float z)` | World-space terrain height at the given position |
| `Render(Renderer)` | Draws each patch at its selected LOD with `GlobalTransform` |
| `Dispose()` | Releases patch GPU resources and the default effect |

The terrain is centered on the origin in local space and spans `Columns - 1` by `Rows - 1`
height field cells scaled by `Scale`. `GetHeight` transforms the world position into terrain
space, interpolates the height field, and applies the terrain scale and world scale.

## TerrainEffect

`TerrainEffect` implements `IEffectTransforms`, `IEffectDirectLight`, and `IEffectFog`.
It supports up to 3 layers configured through `SetLayer`, plus direction lighting and linear
fog from `RenderEnvironment`. See [Effects](../graphics/effects.md#terraineffect).

## Example

```csharp
using Microsoft.Xna.Framework;
using Nursia.SceneGraph;
using Nursia.SceneGraph.Landscape;

var heightField = new HeightField(65, 65);
for (var row = 0; row < heightField.Rows; ++row)
{
	for (var column = 0; column < heightField.Columns; ++column)
	{
		heightField[column, row] = MathF.Sin(column * 0.2f) * MathF.Cos(row * 0.2f) * 2f;
	}
}

var terrain = new TerrainNode(heightField, new Vector3(1f, 1f, 1f), patchSize: 16, detailLevels: 3, skirtScale: 0.1f);
terrain.Layers.Add(new TerrainLayer { Texture = groundTexture, Repeat = new Vector2(8f) });

scene.Root.AddChild(terrain);
```
