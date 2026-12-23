using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Full-screen debug visualization of the scene depth buffer.
/// </summary>
internal sealed class DepthViewEffect : BaseEffect
{
	[Flags]
	private enum DirtyFlags
	{
		None = 0,
		DepthBuffer = 1 << 0,
		CameraPlanes = 1 << 1,
		MaxDepth = 1 << 2,
		All = DepthBuffer | CameraPlanes | MaxDepth
	}

	private readonly EffectParameter _maxDepthParam;
	private readonly EffectParameter _nearPlaneParam;
	private readonly EffectParameter _farPlaneParam;
	private readonly EffectParameter _depthBufferParam;

	private float _maxDepth = 1024f;
	private float _nearPlane = 0.1f;
	private float _farPlane = 200f;
	private Texture2D? _depthBuffer;
	private DirtyFlags dirtyFlags = DirtyFlags.All;

	public DepthViewEffect()
		: base(LoadEffect())
	{
		_maxDepthParam = GetParameter("MaxDepth");
		_nearPlaneParam = GetParameter("NearPlane");
		_farPlaneParam = GetParameter("FarPlane");
		_depthBufferParam = GetParameter("SceneDepthMap");
	}

	public float MaxDepth
	{
		get => _maxDepth;
		set
		{
			_maxDepth = value;
			dirtyFlags |= DirtyFlags.MaxDepth;
		}
	}

	public float NearPlane
	{
		get => _nearPlane;
		set
		{
			_nearPlane = value;
			dirtyFlags |= DirtyFlags.CameraPlanes;
		}
	}

	public float FarPlane
	{
		get => _farPlane;
		set
		{
			_farPlane = value;
			dirtyFlags |= DirtyFlags.CameraPlanes;
		}
	}

	public Texture2D? DepthBuffer
	{
		get => _depthBuffer;
		set
		{
			if (ReferenceEquals(_depthBuffer, value))
			{
				return;
			}

			_depthBuffer = value;
			dirtyFlags |= DirtyFlags.DepthBuffer;
		}
	}

	/// <inheritdoc/>
	public override void SetParameters(RenderParameters parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);
	}

	/// <inheritdoc/>
	protected override void OnApply()
	{
		base.OnApply();

		if ((dirtyFlags & DirtyFlags.DepthBuffer) != 0)
		{
			_depthBufferParam.SetValue(_depthBuffer ?? Resources.WhiteTexture);
			dirtyFlags &= ~DirtyFlags.DepthBuffer;
		}

		if ((dirtyFlags & DirtyFlags.CameraPlanes) != 0)
		{
			_nearPlaneParam.SetValue(_nearPlane);
			_farPlaneParam.SetValue(_farPlane);
			dirtyFlags &= ~DirtyFlags.CameraPlanes;
		}

		if ((dirtyFlags & DirtyFlags.MaxDepth) != 0)
		{
			_maxDepthParam.SetValue(_maxDepth);
			dirtyFlags &= ~DirtyFlags.MaxDepth;
		}
	}

	private EffectParameter GetParameter(string name)
	{
		return Parameters[name]
			?? throw new InvalidOperationException($"Effect parameter '{name}' was not found.");
	}

	private static Effect LoadEffect()
	{
		return EffectsAssets.LoadEffect("DepthView.efb");
	}
}
