using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

/// <summary>
/// Effect that renders meshes without lighting.
/// </summary>
public sealed class UnlitEffect : BaseEffect
{
	private readonly EffectParameter _worldViewProjectionParam;
	private readonly EffectParameter _diffuseColorParam;

	private bool _isDirty = true;
	private Vector4 _diffuseColor = Vector4.One;

	/// <summary>
	/// Initializes a new instance of the <see cref="UnlitEffect"/> class.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Nrs.Game"/> has not been set.
	/// </exception>
	public UnlitEffect()
		: base(LoadEffect())
	{
		_worldViewProjectionParam = GetParameter("WorldViewProjection");
		_diffuseColorParam = GetParameter("DiffuseColor");
	}

	/// <summary>
	/// Gets or sets the diffuse color of the rendered geometry.
	/// </summary>
	public Vector4 DiffuseColor
	{
		get => _diffuseColor;
		set
		{
			if (_diffuseColor == value)
			{
				return;
			}

			_diffuseColor = value;
			_isDirty = true;
		}
	}

	/// <inheritdoc/>
	protected override void OnApply()
	{
		base.OnApply();

		if (!_isDirty)
		{
			return;
		}

		_isDirty = false;
		_diffuseColorParam.SetValue(_diffuseColor);
	}

	/// <inheritdoc/>
	protected override void ApplyTransformParameters()
	{
		_worldViewProjectionParam.SetValue(World * Camera.View * Camera.Projection);
	}

	private static Effect LoadEffect()
	{
		return EffectsAssets.LoadEffect("Unlit.efb");
	}
}
