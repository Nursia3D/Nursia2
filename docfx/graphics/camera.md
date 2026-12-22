# Camera

`Nursia.Graphics.Camera` is a free camera defined by its position and orientation.

## Properties

### Changeable

| Property | Description |
| --- | --- |
| `Position` | World-space position (`Vector3`) |
| `Yaw` | Rotation around the vertical axis in radians |
| `Pitch` | Rotation around the right axis in radians |
| `Roll` | Rotation around the forward axis in radians |
| `AspectRatio` | Viewport width divided by height |
| `FieldOfView` | Vertical field of view in radians |
| `NearPlane` | Near clip plane distance |
| `FarPlane` | Far clip plane distance |

Changing any of these properties marks the camera as dirty.

### Calculated

These properties are calculated on demand and cached until a changeable property is set:

| Property | Description |
| --- | --- |
| `Forward` | Unit direction the camera looks along |
| `Right` | Unit direction pointing to the camera's right |
| `Up` | Unit direction pointing up from the camera |
| `View` | View matrix |
| `Projection` | Projection matrix |

## Example

```csharp
using Microsoft.Xna.Framework;
using Nursia.Graphics;

var camera = new Camera
{
	Position = new Vector3(0f, 2f, 6f),
	Pitch = -0.3f,
	AspectRatio = 16f / 9f
};

Matrix view = camera.View;
Matrix projection = camera.Projection;

Vector3 position = camera.Position + camera.Forward * 4f;
```
