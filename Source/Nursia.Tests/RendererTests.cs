using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.Graphics;
using Nursia.Utility;
using Xunit;

namespace Nursia.Tests;

public sealed class RendererTests
{
	[Fact]
	public void Begin_WithNullCamera_Throws()
	{
		using var renderer = new Renderer();

		Assert.Throws<ArgumentNullException>(() => renderer.Begin(null!, new RenderEnvironment()));
	}

	[Fact]
	public void Begin_WithNullEnvironment_Throws()
	{
		using var renderer = new Renderer();

		Assert.Throws<ArgumentNullException>(() => renderer.Begin(new Camera(), null!));
	}

	[Fact]
	public void DebugRenderType_DefaultsToNormal()
	{
		Assert.Equal(DebugRenderType.Normal, Nrs.Debug.RenderType);
	}

	[Fact]
	public void EnqueuePart_WithNullPart_Throws()
	{
		using var renderer = new Renderer();

		Assert.Throws<ArgumentNullException>(() =>
			renderer.EnqueuePart(null!, Matrix.Identity, null!));
	}

	[Fact]
	public void EnqueuePart_AcceptsBaseEffect()
	{
		MethodInfo[] methods = typeof(Renderer)
			.GetMethods()
			.Where(method => method.Name == nameof(Renderer.EnqueuePart))
			.ToArray();

		Assert.NotEmpty(methods);
		Assert.All(methods, method =>
			Assert.Equal(typeof(BaseEffect), method.GetParameters()[2].ParameterType));
	}

	[Fact]
	public void FrustumCulling_DetectsVisibleAndCulledSpheres()
	{
		var camera = new Camera
		{
			Position = new Vector3(0f, 0f, 5f),
			NearPlane = 0.1f,
			FarPlane = 200f
		};
		var frustum = new BoundingFrustum(camera.View * camera.Projection);
		var sphere = new BoundingSphere(Vector3.Zero, 1f);

		Assert.True(sphere.IntersectsFrustum(frustum));
		Assert.True(sphere.IntersectsFrustum(frustum, Matrix.Identity));
		Assert.False(sphere.IntersectsFrustum(frustum, Matrix.CreateTranslation(0f, 0f, 1000f)));
	}

	[Fact]
	public void FrustumCulling_AccountsForWorldScale()
	{
		var camera = new Camera
		{
			Position = Vector3.Zero,
			NearPlane = 0.1f,
			FarPlane = 200f
		};
		var frustum = new BoundingFrustum(camera.View * camera.Projection);
		var sphere = new BoundingSphere(Vector3.Zero, 1f);
		Matrix translation = Matrix.CreateTranslation(0f, 0f, -205f);

		Assert.False(sphere.IntersectsFrustum(frustum, translation));
		Assert.True(sphere.IntersectsFrustum(frustum, Matrix.CreateScale(10f) * translation));
	}
}
