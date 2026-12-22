using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Graphics;

/// <summary>
/// Renders DigitalRiseModel instances using MonoGame's built-in effect.
/// </summary>
public sealed class Renderer : IDisposable
{
	private readonly GraphicsDevice _device;
	private readonly BasicEffect _effect;

	private bool _frameOpen;
	private bool _disposed;

	private BlendState _savedBlendState = BlendState.Opaque;
	private DepthStencilState _savedDepthStencilState = DepthStencilState.Default;
	private RasterizerState _savedRasterizerState = RasterizerState.CullCounterClockwise;

	private Vector3 _lightDirection = Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f));
	private Vector3 _lightColor = Vector3.One;
	private Vector3 _ambientLightColor = new(0.35f);

	/// <summary>
	/// Initializes a new instance of the <see cref="Renderer"/> class.
	/// </summary>
	/// <param name="device">The graphics device used for rendering.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="device"/> is <see langword="null"/>.
	/// </exception>
	public Renderer(GraphicsDevice device)
	{
		ArgumentNullException.ThrowIfNull(device);

		_device = device;
		_effect = new BasicEffect(device)
		{
			PreferPerPixelLighting = true
		};

		_effect.DirectionalLight0.Enabled = true;
		_effect.DirectionalLight0.SpecularColor = Vector3.Zero;
		_effect.DirectionalLight1.Enabled = false;
		_effect.DirectionalLight2.Enabled = false;

		AmbientLightColor = _ambientLightColor;
		LightDirection = _lightDirection;
		LightColor = _lightColor;
	}

	/// <summary>
	/// Gets the statistics for the current or last frame.
	/// </summary>
	public RenderStatistics Statistics { get; } = new();

	/// <summary>
	/// Gets whether a frame has been started with <see cref="Begin(Matrix, Matrix)"/>
	/// and not yet finished with <see cref="End"/>.
	/// </summary>
	public bool IsFrameOpen => _frameOpen;

	/// <summary>
	/// Gets or sets whether lighting is applied to lit materials.
	/// </summary>
	public bool LightingEnabled { get; set; } = true;

	/// <summary>
	/// Gets or sets the color of ambient lighting.
	/// </summary>
	public Vector3 AmbientLightColor
	{
		get => _ambientLightColor;
		set
		{
			_ambientLightColor = value;
			_effect.AmbientLightColor = value;
		}
	}

	/// <summary>
	/// Gets or sets the direction the directional light travels.
	/// </summary>
	/// <exception cref="ArgumentException">
	/// The assigned value is <see cref="Vector3.Zero"/>.
	/// </exception>
	public Vector3 LightDirection
	{
		get => _lightDirection;
		set
		{
			if (value == Vector3.Zero)
			{
				throw new ArgumentException("Light direction cannot be zero.", nameof(value));
			}

			_lightDirection = Vector3.Normalize(value);
			_effect.DirectionalLight0.Direction = _lightDirection;
		}
	}

	/// <summary>
	/// Gets or sets the diffuse color of the directional light.
	/// </summary>
	public Vector3 LightColor
	{
		get => _lightColor;
		set
		{
			_lightColor = value;
			_effect.DirectionalLight0.DiffuseColor = value;
		}
	}

	/// <summary>
	/// Starts a frame using the view and projection matrices of the specified camera.
	/// </summary>
	/// <param name="camera">The camera whose view and projection matrices are used.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="camera"/> is <see langword="null"/>.
	/// </exception>
	public void Begin(Camera camera)
	{
		ArgumentNullException.ThrowIfNull(camera);
		Begin(camera.View, camera.Projection);
	}

	/// <summary>
	/// Starts a frame using the specified view and projection matrices.
	/// </summary>
	/// <param name="view">The view matrix.</param>
	/// <param name="projection">The projection matrix.</param>
	/// <exception cref="InvalidOperationException">
	/// A frame is already open.
	/// </exception>
	public void Begin(Matrix view, Matrix projection)
	{
		ThrowIfDisposed();

		if (_frameOpen)
		{
			throw new InvalidOperationException("A renderer frame is already open.");
		}

		_frameOpen = true;
		Statistics.Reset();

		_savedBlendState = _device.BlendState;
		_savedDepthStencilState = _device.DepthStencilState;
		_savedRasterizerState = _device.RasterizerState;

		_device.BlendState = BlendState.Opaque;
		_device.DepthStencilState = DepthStencilState.Default;

		_effect.View = view;
		_effect.Projection = projection;
	}

	/// <summary>
	/// Clears the color and depth buffers of the graphics device.
	/// </summary>
	/// <param name="color">The color to clear the back buffer with.</param>
	public void Clear(Color color)
	{
		ThrowIfDisposed();
		EnsureFrameOpen();

		_device.Clear(color);
	}

	/// <summary>
	/// Draws the specified model instance with the identity world transform.
	/// </summary>
	/// <param name="instance">The model instance to draw.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="instance"/> is <see langword="null"/>.
	/// </exception>
	public void Draw(DrModelInstance instance)
	{
		Draw(instance, Matrix.Identity);
	}

	/// <summary>
	/// Draws the specified model instance.
	/// </summary>
	/// <param name="instance">The model instance to draw.</param>
	/// <param name="world">The world transform applied to the model.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="instance"/> is <see langword="null"/>.
	/// </exception>
	public void Draw(DrModelInstance instance, Matrix world)
	{
		ThrowIfDisposed();
		ArgumentNullException.ThrowIfNull(instance);
		EnsureFrameOpen();

		Matrix[] absoluteBoneTransforms = instance.AbsoluteBoneTransforms;

		foreach (DrModelMesh mesh in instance.Model.Meshes)
		{
			foreach (DrModelMeshPart part in mesh.MeshParts)
			{
				DrawPart(part, absoluteBoneTransforms, world);
			}
		}
	}

	/// <summary>
	/// Finishes the current frame and restores the graphics device state.
	/// </summary>
	public void End()
	{
		ThrowIfDisposed();
		EnsureFrameOpen();

		_frameOpen = false;

		_device.BlendState = _savedBlendState;
		_device.DepthStencilState = _savedDepthStencilState;
		_device.RasterizerState = _savedRasterizerState;
	}

	/// <summary>
	/// Releases the effect used by this renderer.
	/// </summary>
	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_effect.Dispose();
		_disposed = true;
	}

	private void DrawPart(DrModelMeshPart part, Matrix[] absoluteBoneTransforms, Matrix world)
	{
		if (part.VertexBuffer is null || part.IndexBuffer is null || part.PrimitiveCount <= 0)
		{
			return;
		}

		VertexDeclaration declaration = part.VertexDeclaration ?? part.VertexBuffer.VertexDeclaration;
		bool isLine = part.PrimitiveType is PrimitiveType.LineList or PrimitiveType.LineStrip;
		bool hasNormal = HasElement(declaration, VertexElementUsage.Normal);
		DrMaterial? material = part.Material;
		Vector4 color = material?.BaseColorFactor ?? Vector4.One;

		_effect.World = GetBoneWorld(part, absoluteBoneTransforms) * world;
		_effect.DiffuseColor = new Vector3(color.X, color.Y, color.Z);
		_effect.Alpha = color.W;
		_effect.TextureEnabled = false;
		_effect.LightingEnabled = LightingEnabled && hasNormal && !isLine && material?.Unlit != true;

		_device.RasterizerState = part.Tag as RasterizerState
			?? (isLine || material?.DoubleSided == true
				? RasterizerState.CullNone
				: RasterizerState.CullCounterClockwise);

		_device.SetVertexBuffer(part.VertexBuffer);
		_device.Indices = part.IndexBuffer;

		foreach (EffectPass pass in _effect.CurrentTechnique.Passes)
		{
			pass.Apply();

			_device.DrawIndexedPrimitives(
				part.PrimitiveType,
				part.VertexOffset,
				part.StartIndex,
				part.PrimitiveCount);

			++Statistics.DrawCalls;

			if (isLine)
			{
				Statistics.Lines += part.PrimitiveCount;
			}
			else
			{
				Statistics.Triangles += part.PrimitiveCount;
			}
		}
	}

	private static Matrix GetBoneWorld(DrModelMeshPart part, Matrix[] absoluteBoneTransforms)
	{
		DrModelBone? parentBone = part.Mesh?.ParentBone;

		return parentBone is not null
			&& (uint)parentBone.Index < (uint)absoluteBoneTransforms.Length
			? absoluteBoneTransforms[parentBone.Index]
			: Matrix.Identity;
	}

	private static bool HasElement(VertexDeclaration declaration, VertexElementUsage usage)
	{
		foreach (VertexElement element in declaration.GetVertexElements())
		{
			if (element.VertexElementUsage == usage)
			{
				return true;
			}
		}

		return false;
	}

	private void EnsureFrameOpen()
	{
		if (!_frameOpen)
		{
			throw new InvalidOperationException("This operation requires an open renderer frame.");
		}
	}

	private void ThrowIfDisposed()
	{
		ObjectDisposedException.ThrowIf(_disposed, this);
	}
}
