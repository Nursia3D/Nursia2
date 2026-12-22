using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Utility;

internal static class GeometryUtils
{
	private const float LodLevelSize = 0.5f;

	public static BoundingSphere TransformSphere(this BoundingSphere sphere, Matrix transform)
	{
		Vector3 center = Vector3.Transform(sphere.Center, transform);
		float scale = MathF.Max(
			new Vector3(transform.M11, transform.M12, transform.M13).Length(),
			MathF.Max(
				new Vector3(transform.M21, transform.M22, transform.M23).Length(),
				new Vector3(transform.M31, transform.M32, transform.M33).Length()));
		return new BoundingSphere(center, sphere.Radius * scale);
	}

	public static bool IntersectsFrustum(this BoundingSphere sphere, BoundingFrustum frustum)
	{
		ArgumentNullException.ThrowIfNull(frustum);
		return frustum.Intersects(sphere);
	}

	public static bool IntersectsFrustum(this BoundingSphere sphere, BoundingFrustum frustum, Matrix world)
	{
		return sphere.TransformSphere(world).IntersectsFrustum(frustum);
	}

	public static int SelectLod(
		this BoundingBox bounds,
		Vector3 cameraPosition,
		float fieldOfView,
		int detailLevels)
	{
		if (detailLevels < 1)
		{
			throw new ArgumentOutOfRangeException(nameof(detailLevels), detailLevels, "Detail levels must be at least 1.");
		}

		if (!float.IsFinite(fieldOfView) || fieldOfView <= 0f || fieldOfView >= MathHelper.Pi)
		{
			throw new ArgumentOutOfRangeException(nameof(fieldOfView), fieldOfView, "Field of view must be in the range (0, Pi).");
		}

		if (detailLevels == 1)
		{
			return 0;
		}

		Vector3 size = bounds.Max - bounds.Min;
		float radius = size.Length() * 0.5f;
		Vector3 center = (bounds.Min + bounds.Max) * 0.5f;
		float distance = Vector3.Distance(center, cameraPosition);
		if (distance <= 0f)
		{
			return 0;
		}

		float screenSpaceSize = radius / distance / MathF.Tan(fieldOfView * 0.5f);
		for (int level = detailLevels - 1; level >= 0; --level)
		{
			float maxScreenSpaceSize = MathF.Pow(LodLevelSize, level + 1);
			if (screenSpaceSize <= maxScreenSpaceSize)
			{
				return level;
			}
		}

		return 0;
	}
}
