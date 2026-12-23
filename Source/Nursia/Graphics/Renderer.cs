using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.Materials;
using Nursia.Utility;

namespace Nursia.Graphics;

/// <summary>
/// Renders mesh parts using provided materials.
/// </summary>
public sealed class Renderer : IDisposable
{
	private static readonly VertexDeclaration InstanceVertexDeclaration = new(
		new VertexElement(0, VertexElementFormat.Vector4, VertexElementUsage.BlendWeight, 0),
		new VertexElement(16, VertexElementFormat.Vector4, VertexElementUsage.BlendWeight, 1),
		new VertexElement(32, VertexElementFormat.Vector4, VertexElementUsage.BlendWeight, 2),
		new VertexElement(48, VertexElementFormat.Vector4, VertexElementUsage.BlendWeight, 3));

	private static readonly RasterizerState WireframeRasterizerState = new()
	{
		CullMode = CullMode.CullCounterClockwiseFace,
		FillMode = FillMode.WireFrame
	};

	private readonly BoundingFrustum _frustum = new(Matrix.Identity);
	private readonly DrawItemList _opaqueItems = new();
	private readonly DrawItemList _screenItems = new();
	private readonly EffectParameters _effectParameters = new();
	private readonly InstanceParameters _instanceParameters = new();
	private readonly VertexBufferBinding[] _instancedVertexBindings = new VertexBufferBinding[2];

	private bool _frameOpen;
	private bool _disposed;
	private bool _auxiliaryPass;
	private Viewport _savedViewport;
	private Color _clearColor = Color.Black;

	private Camera? _camera;
	private RenderEnvironment? _environment;
	private BasicEffect? _boundingSphereEffect;
	private DrModelMeshPart? _boundingSphereMesh;
	private SkyEffect? _skyEffect;
	private VertexBuffer? _fullScreenVertexBuffer;
	private DynamicVertexBuffer? _instanceVertexBuffer;
	private Matrix[]? _instanceTransformBuffer;
	private DepthViewEffect? _depthViewEffect;
	private BlitEffect? _blitEffect;
	private FxaaEffect? _fxaaEffect;
	private RenderTarget2D? _screenTarget;
	private RenderTarget2D? _screenMap;
	private RenderTarget2D? _sceneDepthTarget;

	/// <summary>
	/// Gets the statistics for the current or last frame.
	/// </summary>
	public RenderStatistics Statistics { get; } = new();

	internal Camera? Camera => _camera;

	internal RenderEnvironment Environment => _environment!;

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
		_auxiliaryPass = false;
		_clearColor = Color.Black;
		_opaqueItems.Clear();
		_screenItems.Clear();
		Statistics.Reset();
		_camera = camera;
		_environment = environment;
		_frustum.Matrix = camera.View * camera.Projection;
		_effectParameters.View = camera.View;
		_effectParameters.Projection = camera.Projection;
		_effectParameters.CameraPosition = camera.Position;
		_effectParameters.LightDirection = environment.LightDirection;
		_effectParameters.LightColor = environment.LightColor;
		_effectParameters.AmbientLightColor = environment.AmbientLightColor;
		_effectParameters.FogEnabled = environment.FogEnabled;
		_effectParameters.FogStart = environment.FogStart;
		_effectParameters.FogEnd = environment.FogEnd;
		_effectParameters.FogColor = environment.FogColor;
	}

	/// <summary>
	/// Clears the color and depth buffers of the graphics device.
	/// </summary>
	/// <param name="color">The color to clear the back buffer with.</param>
	public void Clear(Color color)
	{
		ThrowIfDisposed();
		EnsureFrameOpen();

		_clearColor = color;
		GraphicsDevice device = Nrs.GraphicsDevice;
		device.Clear(color);
	}

	/// <summary>
	/// Culls and enqueues the specified mesh part using the specified material.
	/// </summary>
	/// <param name="part">The mesh part to enqueue.</param>
	/// <param name="world">The world transform applied to the mesh part.</param>
	/// <param name="material">The material used to render the mesh part.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="part"/> or <paramref name="material"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// A renderer frame is not open.
	/// </exception>
	public void EnqueuePart(DrModelMeshPart part, Matrix world, IMaterial material)
	{
		EnqueuePart(part, world, material, skinTransforms: null);
	}

	/// <summary>
	/// Culls and enqueues the specified mesh part using the specified material and skinning
	/// transforms.
	/// </summary>
	/// <param name="part">The mesh part to enqueue.</param>
	/// <param name="world">The world transform applied to the mesh part.</param>
	/// <param name="material">The material used to render the mesh part.</param>
	/// <param name="skinTransforms">
	/// The skinning transforms for a skinned mesh part in its current pose, or
	/// <see langword="null"/> for a static mesh part.
	/// </param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="part"/> or <paramref name="material"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="skinTransforms"/> is supplied for a static mesh part.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// A renderer frame is not open, the skinning configuration does not match the mesh part,
	/// the material does not provide a matching effect, or the mesh requires more than
	/// <see cref="Nrs.Constants.MaximumBones"/> bone transforms.
	/// </exception>
	public void EnqueuePart(
		DrModelMeshPart part,
		Matrix world,
		IMaterial material,
		Matrix[]? skinTransforms)
	{
		ThrowIfDisposed();
		ArgumentNullException.ThrowIfNull(part);
		ArgumentNullException.ThrowIfNull(material);
		EnsureFrameOpen();

		EffectVariant variant;
		bool isSkinned = part.Skin is not null;
		if (isSkinned)
		{
			if (skinTransforms is null || skinTransforms.Length == 0)
			{
				throw new InvalidOperationException(
					"Skinned mesh parts require non-empty skin transforms.");
			}

			if (skinTransforms.Length > Nrs.Constants.MaximumBones)
			{
				throw new InvalidOperationException(
					$"Skinned mesh parts support at most {Nrs.Constants.MaximumBones} bone transforms.");
			}

			variant = EffectVariant.Skinned;
		}
		else
		{
			if (skinTransforms is not null)
			{
				throw new ArgumentException(
					"Skin transforms can only be supplied for skinned mesh parts.",
					nameof(skinTransforms));
			}

			variant = EffectVariant.Default;
		}

		if (part.VertexBuffer is null || part.IndexBuffer is null || part.PrimitiveCount <= 0)
		{
			return;
		}

		Matrix cullTransform = skinTransforms is { Length: > 0 }
			? skinTransforms[0] * world
			: world;
		BoundingSphere sphere = part.BoundingSphere.TransformSphere(cullTransform);
		if (!sphere.IntersectsFrustum(_frustum))
		{
			return;
		}

		BaseEffect effect = DrawItemList.GetMaterialEffect(material, variant);
		var item = new DrawItem(part, world, material, variant, effect, sphere, skinTransforms, null);
		if (effect.RequiresScreenBuffer)
		{
			_screenItems.Add(item);
		}
		else
		{
			_opaqueItems.Add(item);
		}
	}

	/// <summary>
	/// Culls and enqueues the specified mesh part drawn at multiple instance transforms.
	/// </summary>
	/// <param name="part">The mesh part to enqueue.</param>
	/// <param name="world">The world transform applied to the node.</param>
	/// <param name="material">The material used to render the mesh part.</param>
	/// <param name="instanceTransforms">The instance transforms, in node-local space.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="part"/>, <paramref name="material"/>, or
	/// <paramref name="instanceTransforms"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="part"/> is skinned.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// A renderer frame is not open, or <paramref name="material"/> does not provide an effect
	/// created for instanced meshes.
	/// </exception>
	public void EnqueueInstancedPart(
		DrModelMeshPart part,
		Matrix world,
		IMaterial material,
		IReadOnlyList<Matrix> instanceTransforms)
	{
		ThrowIfDisposed();
		ArgumentNullException.ThrowIfNull(part);
		ArgumentNullException.ThrowIfNull(material);
		ArgumentNullException.ThrowIfNull(instanceTransforms);
		EnsureFrameOpen();

		if (instanceTransforms.Count == 0)
		{
			return;
		}

		if (part.Skin is not null)
		{
			throw new ArgumentException("Instanced mesh parts cannot be skinned.", nameof(part));
		}

		if (part.VertexBuffer is null || part.IndexBuffer is null || part.PrimitiveCount <= 0)
		{
			return;
		}

		BoundingSphere unionSphere = default;
		bool hasSphere = false;
		bool visible = false;

		for (int i = 0; i < instanceTransforms.Count; ++i)
		{
			Matrix cullTransform = instanceTransforms[i] * world;
			BoundingSphere sphere = part.BoundingSphere.TransformSphere(cullTransform);
			unionSphere = hasSphere ? BoundingSphere.CreateMerged(unionSphere, sphere) : sphere;
			hasSphere = true;

			if (!visible && sphere.IntersectsFrustum(_frustum))
			{
				visible = true;
			}
		}

		if (!visible)
		{
			return;
		}

		BaseEffect effect = DrawItemList.GetMaterialEffect(material, EffectVariant.Instanced);
		var item = new DrawItem(
			part,
			world,
			material,
			EffectVariant.Instanced,
			effect,
			unionSphere,
			null,
			instanceTransforms);
		if (effect.RequiresScreenBuffer)
		{
			_screenItems.Add(item);
		}
		else
		{
			_opaqueItems.Add(item);
		}
	}

	/// <summary>
	/// Finishes the current frame and renders the queued draws.
	/// </summary>
	public void End()
	{
		ThrowIfDisposed();
		EnsureFrameOpen();

		try
		{
			RenderQueuedItems();
		}
		finally
		{
			_opaqueItems.Clear();
			_screenItems.Clear();
			_auxiliaryPass = false;
			_frameOpen = false;
		}
	}

	/// <summary>
	/// Marks the renderer as disposed.
	/// </summary>
	public void Dispose()
	{
		_boundingSphereMesh?.Dispose();
		_boundingSphereEffect?.Dispose();
		_fullScreenVertexBuffer?.Dispose();
		_skyEffect?.Dispose();
		_instanceVertexBuffer?.Dispose();
		_depthViewEffect?.Dispose();
		_blitEffect?.Dispose();
		_fxaaEffect?.Dispose();
		_screenTarget?.Dispose();
		_screenMap?.Dispose();
		_sceneDepthTarget?.Dispose();
		_boundingSphereMesh = null;
		_boundingSphereEffect = null;
		_fullScreenVertexBuffer = null;
		_skyEffect = null;
		_instanceVertexBuffer = null;
		_instanceTransformBuffer = null;
		_depthViewEffect = null;
		_blitEffect = null;
		_fxaaEffect = null;
		_screenTarget = null;
		_screenMap = null;
		_sceneDepthTarget = null;
		_disposed = true;
	}

	private void RenderQueuedItems()
	{
		DebugRenderType renderType = Nrs.Debug.RenderType;

		if (renderType == DebugRenderType.DepthBuffer)
		{
			Viewport viewport = Nrs.GraphicsDevice.Viewport;
			EnsureRenderTargets(viewport.Width, viewport.Height);
			RenderDepthPass();
			RenderDepthView();
			return;
		}

		bool requiresDepthBuffer = renderType == DebugRenderType.Normal && RequiresDepthBuffer();

		Texture2D? depthBuffer = null;
		if (requiresDepthBuffer)
		{
			Viewport viewport = Nrs.GraphicsDevice.Viewport;
			EnsureRenderTargets(viewport.Width, viewport.Height);
			RenderDepthPass();
			depthBuffer = _sceneDepthTarget;
		}

		if (renderType == DebugRenderType.ScreenBuffer)
		{
			Viewport viewport = Nrs.GraphicsDevice.Viewport;
			EnsureRenderTargets(viewport.Width, viewport.Height);
			RenderOpaquePass(depthBuffer);
			Blit(_screenTarget!);
			return;
		}

		if (_screenItems.Count == 0)
		{
			if (!Nrs.GraphicsSettings.FxaaEnabled)
			{
				_opaqueItems.Prepare(depthPass: false);
				RenderSky();
				DrawItems(_opaqueItems, screenBuffer: null, depthBuffer);
				return;
			}

			Viewport viewport = Nrs.GraphicsDevice.Viewport;
			EnsureRenderTargets(viewport.Width, viewport.Height);
			RenderOpaquePass(depthBuffer);
			Present(_screenTarget!);
			return;
		}

		Viewport targetViewport = Nrs.GraphicsDevice.Viewport;
		EnsureRenderTargets(targetViewport.Width, targetViewport.Height);
		RenderOpaquePass(depthBuffer);

		BeginRenderTargetPass(_screenMap!, Color.Black, true, true);
		try
		{
			Blit(_screenTarget!);
		}
		finally
		{
			EndRenderTargetPass();
		}

		_screenItems.Prepare(depthPass: false);
		BeginRenderTargetPass(_screenTarget!, Color.Black, false, false);
		try
		{
			DrawItems(_screenItems, _screenMap, depthBuffer);
		}
		finally
		{
			EndRenderTargetPass();
		}

		Present(_screenTarget!);
	}

	private bool RequiresDepthBuffer()
	{
		foreach (DrawItem item in _opaqueItems)
		{
			if (item.Material.GetEffect(item.Variant).RequiresDepthBuffer)
			{
				return true;
			}
		}

		foreach (DrawItem item in _screenItems)
		{
			if (item.Material.GetEffect(item.Variant).RequiresDepthBuffer)
			{
				return true;
			}
		}

		return false;
	}

	private void RenderOpaquePass(Texture2D? depthBuffer)
	{
		_opaqueItems.Prepare(depthPass: false);
		BeginRenderTargetPass(_screenTarget!, _clearColor, true, false);
		try
		{
			RenderSky();
			DrawItems(_opaqueItems, screenBuffer: null, depthBuffer);
		}
		finally
		{
			EndRenderTargetPass();
		}
	}

	private void RenderDepthView()
	{
		_depthViewEffect ??= new DepthViewEffect();

		Camera camera = _camera!;
		_depthViewEffect.DepthBuffer = _sceneDepthTarget;
		_depthViewEffect.NearPlane = camera.NearPlane;
		_depthViewEffect.FarPlane = camera.FarPlane;
		_depthViewEffect.MaxDepth = camera.FarPlane;
		DrawFullScreen(_depthViewEffect);
	}

	private void RenderDepthPass()
	{
		_opaqueItems.Prepare(depthPass: true);
		BeginRenderTargetPass(_sceneDepthTarget!, Color.White, true, true);
		try
		{
			DrawItems(_opaqueItems, screenBuffer: null, depthBuffer: null, applyMaterial: false);
		}
		finally
		{
			EndRenderTargetPass();
		}
	}

	private void RenderSky()
	{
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

		DrawFullScreen(effect);
	}

	private void DrawItems(
		DrawItemList items,
		Texture2D? screenBuffer,
		Texture2D? depthBuffer,
		bool applyMaterial = true)
	{
		_effectParameters.ScreenBuffer = screenBuffer;
		_effectParameters.DepthBuffer = depthBuffer;

		int currentEffectId = -1;
		foreach (DrawItem item in items)
		{
			BaseEffect effect = item.Effect;
			if (effect.Id != currentEffectId)
			{
				effect.SetEffectParameters(_effectParameters);
				currentEffectId = effect.Id;
				++Statistics.EffectSwitches;
			}

			_instanceParameters.World = item.World;
			_instanceParameters.SkinTransforms = item.SkinTransforms;
			effect.SetInstanceParameters(_instanceParameters);
			if (applyMaterial)
			{
				item.Material.Apply(effect);
			}

			RenderItem(item, applyMaterial);
		}
	}

	private void RenderItem(DrawItem item, bool applyMaterial)
	{
		DrModelMeshPart part = item.Part;
		BaseEffect effect = item.Effect;
		bool isLine = part.PrimitiveType is PrimitiveType.LineList or PrimitiveType.LineStrip;
		GraphicsDevice device = Nrs.GraphicsDevice;

		BlendState? blendState = applyMaterial ? item.Material.BlendState : null;
		DepthStencilState? depthStencilState = applyMaterial ? item.Material.DepthStencilState : null;
		RasterizerState? rasterizerState = applyMaterial ? item.Material.RasterizerState : null;

		BlendState? oldBlendState = null;
		DepthStencilState? oldDepthStencilState = null;
		RasterizerState? oldRasterizerState = null;

		if (blendState != null)
		{
			oldBlendState = device.BlendState;
			device.BlendState = blendState;
		}

		if (depthStencilState != null)
		{
			oldDepthStencilState = device.DepthStencilState;
			device.DepthStencilState = depthStencilState;
		}

		if (rasterizerState != null && !Nrs.Debug.Wireframe)
		{
			oldRasterizerState = device.RasterizerState;
			device.RasterizerState = rasterizerState;
		}

		IReadOnlyList<Matrix>? instanceTransforms = item.InstanceTransforms;
		bool instanced = instanceTransforms is not null;

		if (instanced)
		{
			int instanceCount = instanceTransforms!.Count;
			EnsureInstanceBuffer(instanceCount);

			Matrix[] matrices = _instanceTransformBuffer!;
			for (int i = 0; i < instanceCount; ++i)
			{
				matrices[i] = Matrix.Transpose(instanceTransforms[i]);
			}

			_instanceVertexBuffer!.SetData(matrices, 0, instanceCount, SetDataOptions.Discard);
			_instancedVertexBindings[0] = new VertexBufferBinding(part.VertexBuffer, part.VertexOffset, 0);
			_instancedVertexBindings[1] = new VertexBufferBinding(_instanceVertexBuffer, 0, 1);
			device.SetVertexBuffers(_instancedVertexBindings);
		}
		else
		{
			device.SetVertexBuffer(part.VertexBuffer);
		}

		device.Indices = part.IndexBuffer;

		foreach (EffectPass pass in effect.CurrentTechnique.Passes)
		{
			pass.Apply();

			if (instanced)
			{
				int instanceCount = instanceTransforms!.Count;
				device.DrawInstancedPrimitives(
					part.PrimitiveType,
					0,
					part.StartIndex,
					part.PrimitiveCount,
					instanceCount);

				if (!_auxiliaryPass)
				{
					++Statistics.DrawCalls;
					int primitives = part.PrimitiveCount * instanceCount;
					if (isLine)
					{
						Statistics.Lines += primitives;
					}
					else
					{
						Statistics.Triangles += primitives;
					}
				}
			}
			else
			{
				device.DrawIndexedPrimitives(
					part.PrimitiveType,
					part.VertexOffset,
					part.StartIndex,
					part.PrimitiveCount);

				if (!_auxiliaryPass)
				{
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
		}

		if (blendState != null)
		{
			device.BlendState = oldBlendState!;
		}

		if (depthStencilState != null)
		{
			device.DepthStencilState = oldDepthStencilState!;
		}

		if (oldRasterizerState is not null)
		{
			device.RasterizerState = oldRasterizerState;
		}

		if (!_auxiliaryPass && Nrs.Debug.ShowBoundingSpheres)
		{
			if (instanced)
			{
				int instanceCount = instanceTransforms!.Count;
				for (int i = 0; i < instanceCount; ++i)
				{
					Matrix instanceTransform = instanceTransforms[i];
					DrawBoundingSphere(
						part.BoundingSphere.TransformSphere(instanceTransform * item.World),
						Color.Yellow);
				}
			}
			else
			{
				DrawBoundingSphere(item.Sphere, Color.Yellow);
			}
		}
	}

	private void EnsureInstanceBuffer(int count)
	{
		if (_instanceVertexBuffer is null || _instanceVertexBuffer.VertexCount < count)
		{
			_instanceVertexBuffer?.Dispose();
			_instanceVertexBuffer = new DynamicVertexBuffer(
				Nrs.GraphicsDevice,
				InstanceVertexDeclaration,
				count,
				BufferUsage.WriteOnly);
		}

		if (_instanceTransformBuffer is null || _instanceTransformBuffer.Length < count)
		{
			_instanceTransformBuffer = new Matrix[count];
		}
	}

	private void EnsureRenderTargets(int width, int height)
	{
		if (width <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(width));
		}

		if (height <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(height));
		}

		if (_screenTarget is not null
			&& _screenTarget.Width == width
			&& _screenTarget.Height == height)
		{
			return;
		}

		_screenTarget?.Dispose();
		_screenMap?.Dispose();
		_sceneDepthTarget?.Dispose();

		GraphicsDevice device = Nrs.GraphicsDevice;
		_screenTarget = new RenderTarget2D(
			device,
			width,
			height,
			false,
			SurfaceFormat.Color,
			DepthFormat.Depth24,
			0,
			RenderTargetUsage.PreserveContents);
		_screenMap = new RenderTarget2D(
			device,
			width,
			height,
			false,
			SurfaceFormat.Color,
			DepthFormat.None);
		_sceneDepthTarget = new RenderTarget2D(
			device,
			width,
			height,
			false,
			SurfaceFormat.Single,
			DepthFormat.Depth24);
	}

	private void BeginRenderTargetPass(RenderTarget2D target, Color clearColor, bool clear, bool auxiliary)
	{
		GraphicsDevice device = Nrs.GraphicsDevice;
		_savedViewport = device.Viewport;
		_auxiliaryPass = auxiliary;

		device.SetRenderTarget(target);
		device.Viewport = new Viewport(0, 0, target.Width, target.Height);
		device.ScissorRectangle = new Rectangle(0, 0, target.Width, target.Height);
		device.BlendState = BlendState.Opaque;
		device.DepthStencilState = DepthStencilState.Default;
		device.RasterizerState = !auxiliary && Nrs.Debug.Wireframe
			? WireframeRasterizerState
			: RasterizerState.CullCounterClockwise;

		if (clear)
		{
			ClearOptions options = ClearOptions.Target;
			if (target.DepthStencilFormat != DepthFormat.None)
			{
				options |= ClearOptions.DepthBuffer;
			}

			device.Clear(options, clearColor, 1f, 0);
		}
	}

	private void EndRenderTargetPass()
	{
		GraphicsDevice device = Nrs.GraphicsDevice;
		device.SetRenderTarget(null);
		device.Viewport = _savedViewport;
		device.ScissorRectangle = _savedViewport.Bounds;
		device.BlendState = BlendState.Opaque;
		device.DepthStencilState = DepthStencilState.Default;
		device.RasterizerState = Nrs.Debug.Wireframe
			? WireframeRasterizerState
			: RasterizerState.CullCounterClockwise;
		_auxiliaryPass = false;
	}

	private void Present(Texture2D source)
	{
		if (!Nrs.GraphicsSettings.FxaaEnabled)
		{
			Blit(source);
			return;
		}

		_fxaaEffect ??= new FxaaEffect();
		_fxaaEffect.SourceTexture = source;
		_fxaaEffect.InverseResolution = new Vector2(1f / source.Width, 1f / source.Height);
		DrawFullScreen(_fxaaEffect);
	}

	private void Blit(Texture2D source)
	{
		_blitEffect ??= new BlitEffect();
		_blitEffect.SetSource(source);
		DrawFullScreen(_blitEffect);
	}

	private void DrawFullScreen(Effect effect)
	{
		GraphicsDevice device = Nrs.GraphicsDevice;
		EnsureFullScreenVertexBuffer(device);

		BlendState oldBlendState = device.BlendState;
		DepthStencilState oldDepthStencilState = device.DepthStencilState;
		RasterizerState oldRasterizerState = device.RasterizerState;
		IndexBuffer? oldIndices = device.Indices;

		device.BlendState = BlendState.Opaque;
		device.DepthStencilState = DepthStencilState.None;
		device.RasterizerState = RasterizerState.CullNone;
		device.SetVertexBuffer(_fullScreenVertexBuffer);
		device.Indices = null;

		foreach (EffectPass pass in effect.CurrentTechnique.Passes)
		{
			pass.Apply();

			device.DrawPrimitives(PrimitiveType.TriangleList, 0, 1);

			if (!_auxiliaryPass)
			{
				++Statistics.DrawCalls;
				++Statistics.Triangles;
			}
		}

		device.BlendState = oldBlendState;
		device.DepthStencilState = oldDepthStencilState;
		device.RasterizerState = oldRasterizerState;
		device.Indices = oldIndices;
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
		EnsureFullScreenVertexBuffer(device);
		_skyEffect ??= new SkyEffect();
	}

	private void EnsureFullScreenVertexBuffer(GraphicsDevice device)
	{
		if (_fullScreenVertexBuffer is not null)
		{
			return;
		}

		_fullScreenVertexBuffer = new VertexBuffer(
			device,
			VertexPositionTexture.VertexDeclaration,
			3,
			BufferUsage.WriteOnly);
		_fullScreenVertexBuffer.SetData(new[]
		{
			new VertexPositionTexture(new Vector3(-1f, -1f, 0f), new Vector2(-1f, -1f)),
			new VertexPositionTexture(new Vector3(3f, -1f, 0f), new Vector2(3f, -1f)),
			new VertexPositionTexture(new Vector3(-1f, 3f, 0f), new Vector2(-1f, 3f))
		});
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
