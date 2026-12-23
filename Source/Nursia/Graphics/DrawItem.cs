using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Nursia.Effects;
using Nursia.Materials;

namespace Nursia.Graphics;

internal readonly record struct DrawItem(
	DrModelMeshPart Part,
	Matrix World,
	IMaterial Material,
	EffectVariant Variant,
	BaseEffect? Effect,
	BoundingSphere Sphere,
	Matrix[]? SkinTransforms,
	IReadOnlyList<Matrix>? InstanceTransforms);
