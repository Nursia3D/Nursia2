using Microsoft.Xna.Framework;
using Nursia.Graphics;
using Xunit;

namespace Nursia.Tests;

public sealed class CameraTests
{
	[Fact]
	public void Forward_AtDefaultOrientation_IsNegativeZ()
	{
		var camera = new Camera();

		Assert.Equal(new Vector3(0f, 0f, -1f), camera.Forward);
	}

	[Fact]
	public void Right_AndUp_AtDefaultOrientation_AreAxes()
	{
		var camera = new Camera();

		Assert.Equal(new Vector3(1f, 0f, 0f), camera.Right);
		Assert.Equal(new Vector3(0f, 1f, 0f), camera.Up);
	}

	[Fact]
	public void Position_IsReturnedAsSet()
	{
		var position = new Vector3(1f, 2f, 3f);
		var camera = new Camera { Position = position };

		Assert.Equal(position, camera.Position);
	}

	[Fact]
	public void Yaw_TurnsCameraAroundYAxis()
	{
		var camera = new Camera { Yaw = MathHelper.PiOver2 };

		Vector3 forward = camera.Forward;

		Assert.Equal(-1f, forward.X, 4);
		Assert.Equal(0f, forward.Y, 4);
		Assert.Equal(0f, forward.Z, 4);
	}

	[Fact]
	public void Pitch_RotatesForwardUpwards()
	{
		var camera = new Camera { Pitch = 0.5f };

		Assert.True(camera.Forward.Y > 0f);
		Assert.True(camera.Forward.Z < 0f);
	}

	[Fact]
	public void Roll_RotatesRightAndUp()
	{
		var camera = new Camera { Roll = 0.5f };

		Assert.True(camera.Right.Y > 0f);
		Assert.True(camera.Up.X < 0f);
	}

	[Fact]
	public void BasisVectors_AreUnitAndOrthogonal()
	{
		var camera = new Camera
		{
			Yaw = 0.7f,
			Pitch = -0.3f,
			Roll = 0.2f
		};

		Assert.Equal(1f, camera.Forward.Length(), 4);
		Assert.Equal(1f, camera.Right.Length(), 4);
		Assert.Equal(1f, camera.Up.Length(), 4);
		Assert.Equal(0f, Vector3.Dot(camera.Forward, camera.Right), 4);
		Assert.Equal(0f, Vector3.Dot(camera.Forward, camera.Up), 4);
		Assert.Equal(0f, Vector3.Dot(camera.Right, camera.Up), 4);
	}

	[Fact]
	public void View_TransformsCameraPositionToOrigin()
	{
		var camera = new Camera { Position = new Vector3(1f, 2f, 3f) };

		Vector3 viewPosition = Vector3.Transform(camera.Position, camera.View);

		Assert.Equal(0f, viewPosition.X, 4);
		Assert.Equal(0f, viewPosition.Y, 4);
		Assert.Equal(0f, viewPosition.Z, 4);
	}

	[Fact]
	public void View_TransformsPointInFrontOfCameraToNegativeZ()
	{
		var camera = new Camera
		{
			Position = new Vector3(1f, 2f, 3f),
			Yaw = 0.4f,
			Pitch = 0.2f,
			Roll = 0.1f
		};

		Vector3 point = camera.Position + camera.Forward * 7f;
		Vector3 viewPoint = Vector3.Transform(point, camera.View);

		Assert.Equal(0f, viewPoint.X, 4);
		Assert.Equal(0f, viewPoint.Y, 4);
		Assert.Equal(-7f, viewPoint.Z, 4);
	}

	[Fact]
	public void Version_IncreasesOnEveryInvalidation()
	{
		var camera = new Camera();
		int version = camera.Version;

		void AssertIncrements(Action action)
		{
			action();
			Assert.True(camera.Version > version);
			version = camera.Version;
		}

		AssertIncrements(() => camera.Position = new Vector3(1f, 2f, 3f));
		AssertIncrements(() => camera.Yaw = 0.5f);
		AssertIncrements(() => camera.Pitch = 0.2f);
		AssertIncrements(() => camera.Roll = 0.1f);
		AssertIncrements(() => camera.AspectRatio = 2f);
		AssertIncrements(() => camera.FieldOfView = MathF.PI / 3f);
		AssertIncrements(() => camera.NearPlane = 0.5f);
		AssertIncrements(() => camera.FarPlane = 500f);
	}

	[Fact]
	public void Version_DoesNotChangeWhenCalculatedPropertiesAreAccessed()
	{
		var camera = new Camera();

		_ = camera.Forward;
		_ = camera.View;
		_ = camera.Projection;

		Assert.Equal(0, camera.Version);
	}

	[Fact]
	public void CalculatedProperties_AreRecomputedAfterChanges()
	{
		var camera = new Camera();

		Vector3 firstForward = camera.Forward;
		Matrix firstView = camera.View;
		Matrix firstProjection = camera.Projection;

		camera.Position = new Vector3(1f, 2f, 3f);
		Assert.NotEqual(firstView, camera.View);

		firstView = camera.View;
		camera.Yaw = 0.3f;
		Assert.NotEqual(firstForward, camera.Forward);
		Assert.NotEqual(firstView, camera.View);

		firstView = camera.View;
		camera.Pitch = 0.2f;
		Assert.NotEqual(firstView, camera.View);

		firstView = camera.View;
		camera.Roll = 0.1f;
		Assert.NotEqual(firstView, camera.View);

		firstProjection = camera.Projection;
		camera.AspectRatio = 2f;
		Assert.NotEqual(firstProjection, camera.Projection);

		firstProjection = camera.Projection;
		camera.FieldOfView = MathF.PI / 3f;
		Assert.NotEqual(firstProjection, camera.Projection);

		firstProjection = camera.Projection;
		camera.NearPlane = 0.5f;
		Assert.NotEqual(firstProjection, camera.Projection);

		firstProjection = camera.Projection;
		camera.FarPlane = 500f;
		Assert.NotEqual(firstProjection, camera.Projection);
	}
}
