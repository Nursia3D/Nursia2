using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.Utility;

namespace Nursia.Graphics;

/// <summary>
/// Renders mesh parts using provided effects.
/// </summary>
public sealed class Renderer : IDisposable
{
	private static readonly RasterizerState WireframeRasterizerState = new()
	{
		CullMode = CullMode.CullCounterClockwiseFace,
		FillMode = FillMode.WireFrame
	};

	private readonly BoundingFrustum _frustum = new(Matrix.Identity);

	private bool _frameOpen;
	private bool _disposed;

	private Camera? _camera;
	private RenderEnvironment? _environment;
	private BasicEffect? _boundingSphereEffect;
	private DrModelMeshPart? _boundingSphereMesh;
	private SkyEffect? _skyEffect;
	private VertexBuffer? _skyVertexBuffer;

	/// <summary>
	/// Gets the statistics for the current or last frame.
	/// </summary>
	public RenderStatistics Statistics { get; } = new();

	internal Camera? Camera => _camera;

	/// <summary>
	/// Gets whether a frame has been started with <see cref="Begin(Camera, RenderEnvironment)"/>
	/// and not yet finished with <see cref="End"/>.
	/// </summary>
	public bool IsFrameOpen => _frameOpen;

	/// <summary>
	/// Starts a frame using the specified camera and render environment.
	/// </summary>
	/// <param name="camera">The camera whose view and projection matrices are used.</param>
	/// <param name="environment">The environment settings applied to effects during drawing.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="camera"/> or <paramref name="environment"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// A frame is already open.
	/// </exception>
	public void Begin(Camera camera, RenderEnvironment environment)
	{
		ArgumentNullException.ThrowIfNull(camera);
		ArgumentNullException.ThrowIfNull(environment);
		ThrowIfDisposed();

		if (_frameOpen)
		{
			throw new InvalidOperationException("A renderer frame is already open.");
		}

		GraphicsDevice device = Nrs.GraphicsDevice;
		device.BlendState = BlendState.Opaque;
		device.DepthStencilState = DepthStencilState.Default;
		device.RasterizerState = Nrs.Debug.Wireframe
			? WireframeRasterizerState
			: RasterizerState.CullCounterClockwise;

		_frameOpen = true;
		Statistics.Reset();
		_camera = camera;
		_environment = environment;
		_frustum.Matrix = camera.View * camera.Projection;
	}

	/// <summary>
	/// Clears the color and depth buffers of the graphics device.
	/// </summary>
	/// <param name="color">The color to clear the back buffer with.</param>
	public void Clear(Color color)
	{
		ThrowIfDisposed();
		EnsureFrameOpen();

		GraphicsDevice device = Nrs.GraphicsDevice;
		device.Clear(color);
	}

	/// <summary>
	/// Draws the procedural sky defined by the current frame's render environment.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// A renderer frame is not open.
	/// </exception>
	public void DrawSky()
	{
		ThrowIfDisposed();
		EnsureFrameOpen();

		RenderEnvironment environment = _environment!;
		if (!environment.SkyEnabled)
		{
			return;
		}

		GraphicsDevice device = Nrs.GraphicsDevice;
		EnsureSkyResources(device);

		Camera camera = _camera!;
		SkyEffect effect = _skyEffect!;
		effect.InverseViewProjection = Matrix.Invert(camera.View * camera.Projection);
		effect.CameraPosition = camera.Position;
		effect.SunDirection = -environment.LightDirection;
		effect.SunColor = environment.LightColor;
		effect.ZenithColor = environment.SkyZenithColor;
		effect.HorizonColor = environment.SkyHorizonColor;
		effect.GroundColor = environment.SkyGroundColor;
		effect.SunSize = environment.SkySunSize;
		effect.AtmosphereStrength = environment.SkyAtmosphereStrength;

		BlendState oldBlendState = device.BlendState;
		DepthStencilState oldDepthStencilState = device.DepthStencilState;
		RasterizerState oldRasterizerState = device.RasterizerState;
		IndexBuffer? oldIndices = device.Indices;

		device.BlendState = BlendState.Opaque;
		device.DepthStencilState = DepthStencilState.None;
		device.RasterizerState = RasterizerState.CullNone;
		device.SetVertexBuffer(_skyVertexBuffer);
		device.Indices = null;

		foreach (EffectPass pass in effect.CurrentTechnique.Passes)
		{
			pass.Apply();

			device.DrawPrimitives(PrimitiveType.TriangleList, 0, 1);

			++Statistics.DrawCalls;
			++Statistics.Triangles;
		}

		device.BlendState = oldBlendState;
		device.DepthStencilState = oldDepthStencilState;
		device.RasterizerState = oldRasterizerState;
		device.Indices = oldIndices;
	}

	/// <summary>
	/// Draws the specified mesh part using the specified effect.
	/// </summary>
	/// <param name="part">The mesh part to draw.</param>
	/// <param name="world">The world transform applied to the mesh part.</param>
	/// <param name="effect">The effect used to draw the mesh part.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="part"/> or <paramref name="effect"/> is <see langword="null"/>.
	/// </exception>
	public void Draw(DrModelMeshPart part, Matrix world, Effect effect)
	{
		ThrowIfDisposed();
		ArgumentNullException.ThrowIfNull(part);
		ArgumentNullException.ThrowIfNull(effect);
		EnsureFrameOpen();

		DrawPart(part, world, effect);
	}

	/// <summary>
	/// Finishes the current frame.
	/// </summary>
	public void End()
	{
		ThrowIfDisposed();
		EnsureFrameOpen();

		_frameOpen = false;
	}

	/// <summary>
	/// Marks the renderer as disposed.
	/// </summary>
	public void Dispose()
	{
		_boundingSphereMesh?.Dispose();
		_boundingSphereEffect?.Dispose();
		_skyVertexBuffer?.Dispose();
		_skyEffect?.Dispose();
		_boundingSphereMesh = null;
		_boundingSphereEffect = null;
		_skyVertexBuffer = null;
		_skyEffect = null;
		_disposed = true;
	}

	private void DrawPart(DrModelMeshPart part, Matrix world, Effect effect)
	{
		if (part.VertexBuffer is null || part.IndexBuffer is null || part.PrimitiveCount <= 0)
		{
			return;
		}

		BoundingSphere sphere = part.BoundingSphere.TransformSphere(world);
		if (!sphere.IntersectsFrustum(_frustum))
		{
			return;
		}

		bool isLine = part.PrimitiveType is PrimitiveType.LineList or PrimitiveType.LineStrip;
		GraphicsDevice device = Nrs.GraphicsDevice;

		BaseEffect? baseEffect = effect as BaseEffect;
		BlendState? oldBlendState = null;
		DepthStencilState? oldDepthStencilState = null;
		RasterizerState? oldRasterizerState = null;

		if (baseEffect?.BlendState != null)
		{
			oldBlendState = device.BlendState;
			device.BlendState = baseEffect.BlendState;
		}

		if (baseEffect?.DepthStencilState != null)
		{
			oldDepthStencilState = device.DepthStencilState;
			device.DepthStencilState = baseEffect.DepthStencilState;
		}

		if (baseEffect?.RasterizerState != null)
		{
			oldRasterizerState = device.RasterizerState;
			device.RasterizerState = baseEffect.RasterizerState;
		}

		Camera camera = _camera!;
		RenderEnvironment environment = _environment!;

		if (effect is IEffectTransforms transforms)
		{
			transforms.World = world;
			transforms.View = camera.View;
			transforms.Projection = camera.Projection;
		}

		if (effect is IEffectTransforms2 transforms2)
		{
			transforms2.CameraPosition = camera.Position;
		}

		if (effect is IEffectDirectLight directLight)
		{
			directLight.LightDirection = environment.LightDirection;
			directLight.LightColor = environment.LightColor;
			directLight.AmbientLightColor = environment.AmbientLightColor;
		}

		if (effect is IEffectFog fog)
		{
			fog.FogEnabled = environment.FogEnabled;
			fog.FogStart = environment.FogStart;
			fog.FogEnd = environment.FogEnd;
			fog.FogColor = environment.FogColor;
		}

		device.SetVertexBuffer(part.VertexBuffer);
		device.Indices = part.IndexBuffer;

		foreach (EffectPass pass in effect.CurrentTechnique.Passes)
		{
			pass.Apply();

			device.DrawIndexedPrimitives(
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

		if (baseEffect?.BlendState != null)
		{
			device.BlendState = oldBlendState!;
		}

		if (baseEffect?.DepthStencilState != null)
		{
			device.DepthStencilState = oldDepthStencilState!;
		}

		if (baseEffect?.RasterizerState != null)
		{
			device.RasterizerState = oldRasterizerState!;
		}

		if (Nrs.Debug.ShowBoundingSpheres)
		{
			DrawBoundingSphere(sphere, Color.Yellow);
		}
	}

	private void DrawBoundingSphere(BoundingSphere sphere, Color color)
	{
		if (sphere.Radius <= 0f)
		{
			return;
		}

		GraphicsDevice device = Nrs.GraphicsDevice;
		EnsureBoundingSphereResources(device);

		Camera camera = _camera!;
		BasicEffect effect = _boundingSphereEffect!;
		effect.World = Matrix.CreateScale(sphere.Radius) * Matrix.CreateTranslation(sphere.Center);
		effect.View = camera.View;
		effect.Projection = camera.Projection;
		effect.DiffuseColor = color.ToVector3();
		effect.Alpha = color.A / 255f;

		foreach (EffectPass pass in effect.CurrentTechnique.Passes)
		{
			pass.Apply();
		}

		DrModelMeshPart mesh = _boundingSphereMesh!;
		device.SetVertexBuffer(mesh.VertexBuffer);
		device.Indices = mesh.IndexBuffer;
		device.DrawIndexedPrimitives(
			mesh.PrimitiveType,
			mesh.VertexOffset,
			mesh.StartIndex,
			mesh.PrimitiveCount);

		++Statistics.DrawCalls;
		Statistics.Lines += mesh.PrimitiveCount;
	}

	private void EnsureBoundingSphereResources(GraphicsDevice device)
	{
		if (_boundingSphereMesh is not null)
		{
			return;
		}

		_boundingSphereEffect = new BasicEffect(device)
		{
			LightingEnabled = false,
			TextureEnabled = false,
			VertexColorEnabled = false
		};
		_boundingSphereMesh = MeshPrimitives.CreateSphereLines(device, 1f, 16, 8);
	}

	private void EnsureSkyResources(GraphicsDevice device)
	{
		if (_skyVertexBuffer is not null)
		{
			return;
		}

		_skyVertexBuffer = new VertexBuffer(
			device,
			VertexPositionTexture.VertexDeclaration,
			3,
			BufferUsage.WriteOnly);
		_skyVertexBuffer.SetData(new[]
		{
			new VertexPositionTexture(new Vector3(-1f, -1f, 0f), new Vector2(-1f, -1f)),
			new VertexPositionTexture(new Vector3(3f, -1f, 0f), new Vector2(3f, -1f)),
			new VertexPositionTexture(new Vector3(-1f, 3f, 0f), new Vector2(-1f, 3f))
		});
		_skyEffect = new SkyEffect();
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
