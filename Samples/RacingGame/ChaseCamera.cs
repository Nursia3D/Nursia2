using Microsoft.Xna.Framework;
using Nursia.Graphics;

namespace RacingGame;

internal sealed class ChaseCamera
{
	private const float CameraDistance = 9.5f;
	private const float CameraHeight = 3.8f;
	private const float TargetHeight = 1.15f;
	private const float PositionSharpness = 9f;
	private const float ForwardSharpness = 5f;

	private readonly Camera _camera = new()
	{
		FieldOfView = MathHelper.ToRadians(55f),
		NearPlane = 0.2f,
		FarPlane = 3200f
	};

	private Vector3 _smoothedPosition;
	private Vector3 _smoothedForward = Vector3.Forward;
	private bool _initialized;

	public Camera Camera => _camera;

	public void Reset()
	{
		_initialized = false;
	}

	public void Update(Vector3 carPosition, Vector3 carForward, float deltaSeconds, float aspectRatio)
	{
		Vector3 flatForward = new(carForward.X, 0f, carForward.Z);
		if (flatForward.LengthSquared() < 1e-6f)
		{
			flatForward = Vector3.Forward;
		}
		else
		{
			flatForward.Normalize();
		}

		if (!_initialized)
		{
			_smoothedPosition = carPosition;
			_smoothedForward = flatForward;
			_initialized = true;
		}
		else
		{
			float positionAmount = 1f - MathF.Exp(-PositionSharpness * deltaSeconds);
			float forwardAmount = 1f - MathF.Exp(-ForwardSharpness * deltaSeconds);
			_smoothedPosition = Vector3.Lerp(_smoothedPosition, carPosition, positionAmount);

			Vector3 blendedForward = Vector3.Lerp(_smoothedForward, flatForward, forwardAmount);
			if (blendedForward.LengthSquared() > 1e-6f)
			{
				blendedForward.Normalize();
				_smoothedForward = blendedForward;
			}
		}

		Vector3 target = _smoothedPosition + Vector3.Up * TargetHeight;
		Vector3 cameraPosition = _smoothedPosition
			- _smoothedForward * CameraDistance
			+ Vector3.Up * CameraHeight;
		cameraPosition.Y = MathF.Max(cameraPosition.Y, Track.WaterLevel + 1.4f);

		Vector3 direction = target - cameraPosition;
		if (direction.LengthSquared() < 1e-6f)
		{
			direction = Vector3.Forward;
		}
		else
		{
			direction.Normalize();
		}

		_camera.Position = cameraPosition;
		_camera.Yaw = MathF.Atan2(-direction.X, -direction.Z);
		_camera.Pitch = MathF.Asin(Math.Clamp(direction.Y, -1f, 1f));
		_camera.Roll = 0f;
		_camera.AspectRatio = aspectRatio;
	}
}
