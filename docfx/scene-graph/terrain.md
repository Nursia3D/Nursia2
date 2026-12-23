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
| `ComputeNormal(int sampleX, int sampleZ, Vector3 scale)` | Normalized surface normal from the height field gradient |

A `HeightField` can be initialized with dimensions or from a row-major `float[]`.

## TerrainLayer

`TerrainLayer` describes one paint texture layer of a terrain:

| Property | Description |
| --- | --- |
| `Texture` | Paint texture; white when `null` |
| `Repeat` | Texture repeat count across the terrain |
| `BlendMask` | Mask dotted with the splat RGBA channels to produce the layer weight |
| `Tint` | Color tint multiplied with the paint texture |

For example, a layer using the red splat channel has `BlendMask = new Vector4(1, 0, 0, 0)`.

## TerrainPatch

`TerrainPatch` represents a square section of the terrain, tiled on shared height field
sample indices so neighbouring patches meet at identical coordinates.

| Member | Description |
| --- | --- |
| `Index`, `Row`, `Column` | Patch identity and grid position |
| `SampleX1`, `SampleZ1`, `SampleX2`, `SampleZ2` | Inclusive height field sample bounds |
| `Bounds`, `BoundingSphere` | Base-LOD patch bounds, excluding skirts |
| `Lods` | Generated `DrModelMeshPart` list, indexed by detail level |
| `GenerateLods()` | Generates every LOD mesh part and uploads GPU buffers |
| `SelectLod(Camera)`, `SelectMeshPart(Camera)` | Selects the appropriate patch LOD |
| `GetMeshPart(int)` | Gets a generated `DrModelMeshPart` for a LOD level |
| `Dispose()` | Releases the patch vertex/index buffers |

Each LOD level is stored as a `DigitalRiseModel.DrModelMeshPart`. Levels are built from the
height field with full-resolution neighbor normals, terrain UVs, and optional vertical skirts.
LOD selection uses a screen-space size metric: the patch's approximate bounding radius divided
by camera distance and `tan(fov / 2)`, compared against `0.5^(level + 1)` thresholds.

## TerrainNode

`TerrainNode` derives from `SceneNode` and renders a grid of terrain patches:

```csharp
public TerrainNode(
	HeightField heightField,
	Vector3 scale,
	int patchSize = TerrainNode.DefaultPatchSize,
	int detailLevels = TerrainNode.DefaultDetailLevels,
	float skirtScale = TerrainNode.DefaultSkirtScale)
```

The defaults are `patchSize = 32`, `detailLevels = 3`, and `skirtScale = 0.1`. The
single-argument constructor uses unit scale.

| Member | Description |
| --- | --- |
| `HeightField`, `Scale` | Terrain data and local scale |
| `PatchSize`, `DetailLevels`, `SkirtScale` | Geometry generation settings |
| `Patches` | Generated `TerrainPatch` list |
| `Bounds` | Local bounding box of the terrain surface, excluding skirts |
| `SplatTexture` | Splat map whose RGBA channels determine the paint layer weights; delegates to `Material` |
| `Layers` | Paint texture layers applied to the terrain; at most 4; delegates to `Material` |
| `Material` | `TerrainMaterial` used to draw the terrain, created lazily if not assigned |
| `GenerateLods()` | Generates all patch LOD mesh parts; called on first render if omitted |
| `GetHeight(float x, float z)` | World-space terrain height at the given position |
| `Render(Renderer)` | Draws each patch at its selected LOD with `GlobalTransform` |
| `Dispose()` | Releases patch GPU resources |

The terrain is centered on the origin in local space and spans `Columns - 1` by `Rows - 1`
height field cells scaled by `Scale`. `GetHeight` transforms the world position into terrain
space, interpolates the height field, and applies the terrain scale and world scale.

## TerrainMaterial and TerrainEffect

`TerrainNode.Material` is a `TerrainMaterial` that supplies a `TerrainEffect` and applies the
terrain's `SplatTexture` and `Layers` before each draw. `TerrainEffect` supports up to 4 paint
textures with 4 repeats, 4 blend masks, and 4 color tints configured through `SetLayer`, plus one
splat texture, directional lighting, and linear fog from `RenderEnvironment`. It copies
effect-level lighting and fog values from `EffectParameters` and the world transform from
`InstanceParameters`. See [Effects and Materials](../graphics/effects.md#materials).

## Debug LOD coloring

Set `Nrs.Debug.ShowTerrainLods = true` to tint every terrain patch with a color corresponding to
its selected LOD level. The tint is applied during terrain rendering without changing the
terrain layers.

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

var terrain = new TerrainNode(
	heightField,
	new Vector3(1f, 1f, 1f),
	patchSize: 16,
	detailLevels: 3,
	skirtScale: 0.1f);
terrain.SplatTexture = splatTexture;
terrain.Layers.Add(new TerrainLayer
{
	Texture = groundTexture,
	Repeat = new Vector2(8f),
	BlendMask = new Vector4(1f, 0f, 0f, 0f)
});

scene.Root.AddChild(terrain);
```
