using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Nursia.SceneGraph;

namespace RacingGame;

internal sealed class OpponentCar : IDisposable
{
	private const float RideHeight = 0.666f;

	private readonly CarVisual _visual;
	private readonly float _baseSpeed;
	private readonly float _laneOffset;
	private readonly float _phase;
	private float _distanceAlong;
	private float _speed;
	private float _steerAngle;

	public OpponentCar(
		DrModel carModel,
		Track track,
		Vector4 color,
		float startOffset,
		float laneOffset,
		float baseSpeed,
		int index)
	{
		ArgumentNullException.ThrowIfNull(carModel);
		ArgumentNullException.ThrowIfNull(track);

		_visual = new CarVisual(carModel);
		_visual.SetMaterialColor("CarPaint", color);
		var accentColor = new Vector4(color.X * 0.45f, color.Y * 0.45f, color.Z * 0.45f, 1f);
		_visual.SetMaterialColor("CarPaintDark", accentColor);

		_baseSpeed = baseSpeed;
		_laneOffset = laneOffset;
		_phase = index * 1.7f;
		_distanceAlong = track.StartDistance - Track.StartGridBackDistance + startOffset;
		RaceDistance = startOffset;
		_speed = 0f;

		Update(0f, track, 0f);
	}

	public SceneNode Root => _visual.Root;

	public float RaceDistance { get; private set; }

	public Vector3 Position { get; private set; }

	public Quaternion Orientation { get; private set; }

	public Vector3 LinearVelocity { get; private set; }

	public void Update(float deltaSeconds, Track track, float elapsedSeconds)
	{
		ArgumentNullException.ThrowIfNull(track);

		TrackLocation location = track.GetLocationAtDistance(_distanceAlong);
		TrackLocation ahead = track.GetLocationAtDistance(_distanceAlong + 20f + _speed * 0.8f);

		Vector3 hereDirection = Vector3.Normalize(location.Tangent);
		Vector3 aheadDirection = Vector3.Normalize(ahead.Tangent);
		float dot = hereDirection.X * aheadDirection.X + hereDirection.Z * aheadDirection.Z;
		float crossY = hereDirection.Z * aheadDirection.X - hereDirection.X * aheadDirection.Z;
		float headingError = MathF.Atan2(crossY, dot);

		float cornering = Math.Clamp((1f - Vector3.Dot(hereDirection, aheadDirection)) * 3f, 0f, 0.32f);
		float targetSpeed = _baseSpeed * (1f - cornering)
			+ 0.4f * MathF.Sin(elapsedSeconds * 0.31f + _phase);
		_speed += (targetSpeed - _speed) * (1f - MathF.Exp(-3f * deltaSeconds));

		if (deltaSeconds > 0f)
		{
			float advance = _speed * deltaSeconds;
			_distanceAlong += advance;
			RaceDistance += advance;
		}

		_steerAngle = Math.Clamp(headingError * 1.4f, -0.32f, 0.32f);

		location = track.GetLocationAtDistance(_distanceAlong);
		Vector3 forward = Vector3.Normalize(location.Tangent);
		Vector3 right = Vector3.Cross(forward, Vector3.Up);
		right = right.LengthSquared() > 1e-6f ? Vector3.Normalize(right) : Vector3.Right;
		Vector3 up = Vector3.Normalize(Vector3.Cross(right, forward));

		Vector3 position = location.Point + right * _laneOffset;
		position.Y += RideHeight;

		var rotation = new Matrix(
			right.X, right.Y, right.Z, 0f,
			up.X, up.Y, up.Z, 0f,
			-forward.X, -forward.Y, -forward.Z, 0f,
			0f, 0f, 0f, 1f);
		Position = position;
		Orientation = Quaternion.CreateFromRotationMatrix(rotation);
		LinearVelocity = forward * _speed;

		Matrix transform = rotation * Matrix.CreateTranslation(position);
		_visual.UpdateKinematic(transform, _speed, _steerAngle, deltaSeconds);
	}

	public void Dispose()
	{
		_visual.Dispose();
	}
}
