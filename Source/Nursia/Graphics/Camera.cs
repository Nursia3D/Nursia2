using Microsoft.Xna.Framework;

namespace Nursia.Graphics;

/// <summary>
/// Free camera defined by its position and yaw, pitch and roll orientation.
/// </summary>
public sealed class Camera
{
	private Vector3 _position;
	private float _yaw;
	private float _pitch;
	private float _roll;
	private float _aspectRatio = 16f / 9f;
	private float _fieldOfView = MathHelper.PiOver4;
	private float _nearPlane = 0.1f;
	private float _farPlane = 200f;

	private bool _isDirty = true;

	private Vector3 _forward;
	private Vector3 _right;
	private Vector3 _up;
	private Matrix _view;
	private Matrix _projection;

	/// <summary>
	/// Gets the version number, incremented whenever the camera is invalidated.
	/// </summary>
	public int Version { get; private set; }

	/// <summary>
	/// Gets or sets the world-space position of the camera.
	/// </summary>
	public Vector3 Position
	{
		get => _position;
		set
		{
			_position = value;
			Invalidate();
		}
	}

	/// <summary>
	/// Gets or sets the yaw angle in radians.
	/// </summary>
	public float Yaw
	{
		get => _yaw;
		set
		{
			_yaw = value;
			Invalidate();
		}
	}

	/// <summary>
	/// Gets or sets the pitch angle in radians.
	/// </summary>
	public float Pitch
	{
		get => _pitch;
		set
		{
			_pitch = value;
			Invalidate();
		}
	}

	/// <summary>
	/// Gets or sets the roll angle in radians.
	/// </summary>
	public float Roll
	{
		get => _roll;
		set
		{
			_roll = value;
			Invalidate();
		}
	}

	/// <summary>
	/// Gets or sets the viewport aspect ratio (width divided by height).
	/// </summary>
	public float AspectRatio
	{
		get => _aspectRatio;
		set
		{
			_aspectRatio = value;
			Invalidate();
		}
	}

	/// <summary>
	/// Gets or sets the vertical field of view in radians.
	/// </summary>
	public float FieldOfView
	{
		get => _fieldOfView;
		set
		{
			_fieldOfView = value;
			Invalidate();
		}
	}

	/// <summary>
	/// Gets or sets the near clip plane distance.
	/// </summary>
	public float NearPlane
	{
		get => _nearPlane;
		set
		{
			_nearPlane = value;
			Invalidate();
		}
	}

	/// <summary>
	/// Gets or sets the far clip plane distance.
	/// </summary>
	public float FarPlane
	{
		get => _farPlane;
		set
		{
			_farPlane = value;
			Invalidate();
		}
	}

	/// <summary>
	/// Gets the unit direction the camera looks along.
	/// </summary>
	public Vector3 Forward
	{
		get
		{
			EnsureCalculated();
			return _forward;
		}
	}

	/// <summary>
	/// Gets the unit direction pointing to the camera's right.
	/// </summary>
	public Vector3 Right
	{
		get
		{
			EnsureCalculated();
			return _right;
		}
	}

	/// <summary>
	/// Gets the unit direction pointing up from the camera.
	/// </summary>
	public Vector3 Up
	{
		get
		{
			EnsureCalculated();
			return _up;
		}
	}

	/// <summary>
	/// Gets the view matrix.
	/// </summary>
	public Matrix View
	{
		get
		{
			EnsureCalculated();
			return _view;
		}
	}

	/// <summary>
	/// Gets the projection matrix.
	/// </summary>
	public Matrix Projection
	{
		get
		{
			EnsureCalculated();
			return _projection;
		}
	}

	private void Invalidate()
	{
		_isDirty = true;
		++Version;
	}

	private void EnsureCalculated()
	{
		if (!_isDirty)
		{
			return;
		}

		Matrix orientation = Matrix.CreateFromYawPitchRoll(_yaw, _pitch, _roll);

		_forward = Vector3.Transform(Vector3.Forward, orientation);
		_right = Vector3.Transform(Vector3.Right, orientation);
		_up = Vector3.Transform(Vector3.Up, orientation);

		_view = Matrix.CreateLookAt(_position, _position + _forward, _up);
		_projection = Matrix.CreatePerspectiveFieldOfView(
			_fieldOfView,
			_aspectRatio,
			_nearPlane,
			_farPlane);

		_isDirty = false;
	}
}
