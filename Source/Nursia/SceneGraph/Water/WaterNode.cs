using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.Graphics;

namespace Nursia.SceneGraph.Water;

/// <summary>
/// A scene node that renders a flat water surface.
/// </summary>
public sealed class WaterNode : SceneNode, IDisposable
{
	private readonly float _width;
	private readonly float _depth;
	private WaterSettings _settings;
	private DrModelMeshPart? _mesh;
	private WaterEffect? _effect;
	private bool _ownsEffect;
	private bool _disposed;

	/// <summary>
	/// Initializes a new instance of the <see cref="WaterNode"/> class.
	/// </summary>
	/// <param name="width">The size of the water plane along the X axis.</param>
	/// <param name="depth">The size of the water plane along the Z axis.</param>
	/// <param name="settings">Optional water appearance settings.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="width"/> or <paramref name="depth"/> is not a finite positive number.
	/// </exception>
	public WaterNode(float width, float depth, WaterSettings? settings = null)
	{
		if (!float.IsFinite(width) || width <= 0f)
		{
			throw new ArgumentOutOfRangeException(nameof(width), "Width must be a finite, positive number.");
		}

		if (!float.IsFinite(depth) || depth <= 0f)
		{
			throw new ArgumentOutOfRangeException(nameof(depth), "Depth must be a finite, positive number.");
		}

		_width = width;
		_depth = depth;
		_settings = settings ?? new WaterSettings();
		Flags = SceneNodeFlags.Renderable;
	}

	/// <summary>
	/// Gets the size of the water plane along the X axis.
	/// </summary>
	public float Width => _width;

	/// <summary>
	/// Gets the size of the water plane along the Z axis.
	/// </summary>
	public float Depth => _depth;

	/// <summary>
	/// Gets or sets the water appearance settings.
	/// </summary>
	/// <exception cref="ArgumentNullException">
	/// The assigned value is <see langword="null"/>.
	/// </exception>
	public WaterSettings Settings
	{
		get => _settings;
		set
		{
			ArgumentNullException.ThrowIfNull(value);
			_settings = value;
		}
	}

	/// <summary>
	/// Gets or sets the elapsed animation time in seconds.
	/// </summary>
	public float Time { get; set; }

	/// <summary>
	/// Gets or sets the effect used to render the water. A new <see cref="WaterEffect"/> is
	/// created on first access when no effect is assigned.
	/// </summary>
	/// <exception cref="ArgumentNullException">
	/// The assigned value is <see langword="null"/>.
	/// </exception>
	public WaterEffect Effect
	{
		get
		{
			if (_effect is null)
			{
				_effect = new WaterEffect();
				_ownsEffect = true;
			}

			return _effect;
		}
		set
		{
			ArgumentNullException.ThrowIfNull(value);
			_effect = value;
			_ownsEffect = false;
		}
	}

	/// <inheritdoc/>
	public override void Render(Renderer renderer)
	{
		ArgumentNullException.ThrowIfNull(renderer);
		ObjectDisposedException.ThrowIf(_disposed, this);

		_mesh ??= MeshPrimitives.CreatePlane(Nrs.GraphicsDevice, _width, _depth, 1, 1, false);

		WaterEffect effect = Effect;
		effect.ApplySettings(_settings);
		effect.Time = Time;

		if (renderer.IsFrameOpen)
		{
			RenderEnvironment environment = renderer.Environment;
			effect.SkyHorizonColor = environment.SkyHorizonColor;
			effect.SkyZenithColor = environment.SkyZenithColor;

			if (renderer.Camera is Camera camera)
			{
				effect.NearPlane = camera.NearPlane;
				effect.FarPlane = camera.FarPlane;
			}
		}

		renderer.EnqueuePart(_mesh, GlobalTransform, effect);
		base.Render(renderer);
	}

	/// <summary>
	/// Releases the GPU resources used by the water and its default effect.
	/// </summary>
	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;

		_mesh?.Dispose();
		_mesh = null;

		if (_ownsEffect)
		{
			_effect?.Dispose();
		}

		_effect = null;
	}
}
