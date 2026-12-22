using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Base class for Nursia effects.
/// </summary>
public abstract class BaseEffect : Effect
{
	private Camera _camera = new();
	private Matrix _world = Matrix.Identity;
	private int _appliedCameraVersion = -1;
	private bool _isDirty = true;

	/// <summary>
	/// Initializes a new instance of the <see cref="BaseEffect"/> class by cloning the specified effect.
	/// </summary>
	/// <param name="effect">The effect to clone.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="effect"/> is <see langword="null"/>.
	/// </exception>
	protected BaseEffect(Effect effect)
		: base(effect ?? throw new ArgumentNullException(nameof(effect)))
	{
	}

	/// <summary>
	/// Gets or sets the camera used to render with this effect.
	/// </summary>
	/// <exception cref="ArgumentNullException">
	/// The assigned value is <see langword="null"/>.
	/// </exception>
	public Camera Camera
	{
		get => _camera;
		set
		{
			ArgumentNullException.ThrowIfNull(value);

			if (ReferenceEquals(_camera, value))
			{
				return;
			}

			_camera = value;
			Invalidate();
		}
	}

	/// <summary>
	/// Gets or sets the world transform applied to geometry drawn with this effect.
	/// </summary>
	public Matrix World
	{
		get => _world;
		set
		{
			if (_world == value)
			{
				return;
			}

			_world = value;
			Invalidate();
		}
	}

	/// <summary>
	/// Gets the camera version that was last applied to the effect parameters.
	/// </summary>
	protected int AppliedCameraVersion => _appliedCameraVersion;

	/// <summary>
	/// Gets or sets the optional blend state.
	/// </summary>
	public BlendState? BlendState { get; set; }

	/// <summary>
	/// Gets or sets the optional depth-stencil state.
	/// </summary>
	public DepthStencilState? DepthStencilState { get; set; }

	/// <summary>
	/// Gets or sets the optional rasterizer state.
	/// </summary>
	public RasterizerState? RasterizerState { get; set; }

	/// <summary>
	/// Gets or sets the optional sampler state.
	/// </summary>
	public SamplerState? SamplerState { get; set; }

	/// <summary>
	/// Marks the transform parameters as invalid so they are applied on the next pass.
	/// </summary>
	protected void Invalidate()
	{
		_isDirty = true;
	}

	/// <inheritdoc/>
	protected override void OnApply()
	{
		base.OnApply();

		if (_appliedCameraVersion != Camera.Version || _isDirty)
		{
			ApplyTransformParameters();
			_isDirty = false;
			_appliedCameraVersion = Camera.Version;
		}
	}

	/// <summary>
	/// Applies transform-related parameters after the camera or world transform has changed.
	/// </summary>
	protected abstract void ApplyTransformParameters();

	/// <summary>
	/// Gets the effect parameter with the specified name.
	/// </summary>
	/// <param name="name">The parameter name.</param>
	/// <returns>The effect parameter.</returns>
	/// <exception cref="InvalidOperationException">
	/// A parameter with the specified name was not found.
	/// </exception>
	protected EffectParameter GetParameter(string name)
	{
		return Parameters[name]
			?? throw new InvalidOperationException($"Effect parameter '{name}' was not found.");
	}
}
