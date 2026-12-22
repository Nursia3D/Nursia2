using Microsoft.Xna.Framework;
using Nursia.Graphics;

namespace Character;

/// <summary>
/// Third-person chase camera that orbits behind the character and follows its jump height.
/// </summary>
internal sealed class CharacterCamera
{
	private const float PitchPerPixel = 0.004f;
	private const float MinPitch = -0.2f;
	private const float MaxPitch = 1f;
	private const float CameraDistance = 4.5f;
	private const float CameraHeight = 1.2f;

	/// <summary>
	/// How quickly the camera catches up to the character's jump height. Higher follows more
	/// tightly; this value keeps the ground from snapping while still tracking the arc.
	/// </summary>
	private const float CameraFollowSharpness = 10f;

	private readonly Camera _camera = new()
	{
		NearPlane = 0.1f,
		FarPlane = 200f
	};
	private readonly CommandLineOptions _options;

	private float _pitch = 0.25f;
	private float _heightOffset;

	public CharacterCamera(CommandLineOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);

		_options = options;
	}

	public Camera Camera => _camera;

	public void AdjustPitch(float deltaPixels)
	{
		_pitch = Math.Clamp(
			_pitch + deltaPixels * PitchPerPixel,
			MinPitch,
			MaxPitch);
	}

	/// <summary>
	/// Smoothly tracks the character's jump height so the camera rises and falls with it. The
	/// exponential smoothing is frame-rate independent, so the follow feels the same at any frame
	/// time, and it settles exactly on the ground height when the character lands.
	/// </summary>
	public void Follow(float targetHeight, float deltaSeconds)
	{
		float amount = 1f - MathF.Exp(-CameraFollowSharpness * deltaSeconds);
		_heightOffset += (targetHeight - _heightOffset) * amount;
	}

	/// <summary>
	/// The camera orbits behind the character's back. Pitch lifts it above or below the shoulder
	/// line while the look direction stays aimed at the character, and the target rises with a
	/// jump so the character stays framed.
	/// </summary>
	public void Update(Vector3 position, Vector3 forward, float aspectRatio)
	{
		Vector3 target = position + Vector3.Up * (CameraHeight + _heightOffset);

		// Orbit behind the character, lifting the camera as pitch grows. The camera options let
		// automated captures frame the character without touching the sample's code.
		Vector3 right = Vector3.Cross(forward, Vector3.Up);
		Vector3 offset = Vector3.Transform(
			-forward * (_options.CameraDistanceScale ?? CameraDistance),
			Matrix.CreateFromAxisAngle(right, -(_options.Pitch ?? _pitch)));
		Vector3 cameraPosition = target + offset;
		Vector3 direction = Vector3.Normalize(target - cameraPosition);

		_camera.Position = cameraPosition;
		_camera.Yaw = MathF.Atan2(-direction.X, -direction.Z);
		_camera.Pitch = MathF.Asin(Math.Clamp(direction.Y, -1f, 1f));
		_camera.Roll = 0f;
		_camera.AspectRatio = aspectRatio;
	}
}
