# Mesh, Model and Primitive Nodes

`SceneNode` subclasses for visual geometry.

## MeshNodeBase

`Nursia.SceneGraph.MeshNodeBase` is an abstract `SceneNode` backed by a
`DigitalRiseModel.DrModelMeshPart`:

| Member | Description |
| --- | --- |
| `Mesh` | Mesh part drawn for the node |
| `Effect` | `Effect?` used to draw the node; must be set before rendering |
| `Flags` | Initialized to `SceneNodeFlags.Renderable` |

`Render(Renderer)` draws `Mesh` with `GlobalTransform` using `Effect`, then renders its
children. It throws `InvalidOperationException` if `Effect` is not set.

## ModelNode

`Nursia.SceneGraph.ModelNode` is a `SceneNode` that renders every mesh part of a
`DigitalRiseModel.DrModelInstance`:

| Member | Description |
| --- | --- |
| `ModelNode(DrModelInstance instance)` | Creates a node for the model instance |
| `Instance` | The rendered `DrModelInstance` |
| `Effect` | `Effect?` used to draw the model; must be set before rendering |
| `Flags` | Initialized to `SceneNodeFlags.Renderable` |

For each mesh part, `Render(Renderer)` computes:

- Skinned parts (`part.Skin != null`): `Instance.GetSkinTransforms(skin.Index)` is supplied to
  the renderer and `GlobalTransform` is the world transform.
- Static parts: the part's parent bone absolute transform is multiplied by `GlobalTransform`.

Skinned models require an effect created for skinned meshes, such as
`new BlinnPhongEffect(skinned: true)` or `new UnlitEffect(skinned: true)`. `Render` throws
`InvalidOperationException` if `Effect` is not set or if the effect does not match the part's
skinning state.

## PrimitiveNodeBase

`Nursia.SceneGraph.Primitives.PrimitiveNodeBase` derives from `MeshNodeBase` and provides the
shared primitive API:

| Member | Description |
| --- | --- |
| `CullClockwise` | Whether to emit counter-clockwise front faces; changing it marks the mesh dirty |
| `Mesh` | Lazily creates the mesh via `CreateMesh()` and caches it until marked dirty |
| `SetDirty()` | Marks the mesh for recreation on the next `Mesh` access |
| `CreateMesh()` | Abstract method implemented by each primitive node to create its mesh part |

`CreateMesh()` uses `Nrs.GraphicsDevice`, so `Nrs.Game` must be set before accessing `Mesh`.
When `Mesh` is recreated, the previous mesh part is disposed. Derived primitive nodes expose
their shape parameters as properties that call `SetDirty()` when changed.

## Primitive nodes

All primitive nodes live in `Nursia.SceneGraph.Primitives`, derive from `PrimitiveNodeBase`, and
implement `CreateMesh()` using `DigitalRiseModel.MeshPrimitives`:

| Class | Factory | Constructor parameters | Properties |
| --- | --- | --- | --- |
| `PlaneNode` | `CreatePlane` | `width, depth, segmentsX = 1, segmentsZ = 1, cullClockwise = false` | `Width`, `Depth`, `SegmentsX`, `SegmentsZ` |
| `BoxNode` | `CreateBox` | `size, cullClockwise = false` | `Size` |
| `SphereNode` | `CreateSphere` | `radius, slices = 32, stacks = 16, cullClockwise = false` | `Radius`, `Slices`, `Stacks` |
| `CylinderNode` | `CreateCylinder` | `radius, height, slices = 32, cullClockwise = false` | `Radius`, `Height`, `Slices` |
| `ConeNode` | `CreateCone` | `radius, height, slices = 32, cullClockwise = false` | `Radius`, `Height`, `Slices` |
| `CapsuleNode` | `CreateCapsule` | `radius, height, slices = 32, stacks = 12, cullClockwise = false` | `Radius`, `Height`, `Slices`, `Stacks` |
| `TorusNode` | `CreateTorus` | `majorRadius, minorRadius, majorSlices = 40, minorSlices = 20, cullClockwise = false` | `MajorRadius`, `MinorRadius`, `MajorSlices`, `MinorSlices` |

## Example

```csharp
using Microsoft.Xna.Framework;
using Nursia.SceneGraph;
using Nursia.SceneGraph.Primitives;

var root = new SceneNode();
var box = new BoxNode(new Vector3(2f))
{
	LocalTransform = Matrix.CreateTranslation(0f, 1f, 0f)
};

root.AddChild(box);

box.Size = new Vector3(3f, 1f, 2f); // marks the mesh dirty; recreated on next Mesh access
```

A skinned model can be added with `ModelNode`:

```csharp
var model = assetManager.LoadDrModel(Nrs.GraphicsDevice, "character.gltf");
var node = new ModelNode(new DrModelInstance(model))
{
	Effect = new BlinnPhongEffect(skinned: true)
};
root.AddChild(node);
```
