using Microsoft.Xna.Framework;
using Nursia.Effects;
using Nursia.Graphics;

namespace Nursia.SceneGraph;

/// <summary>
/// Root container for a scene graph and lighting settings.
/// </summary>
public class Scene
{
	private SceneNode _root;
	private Vector3 _sunLightDirection = Vector3.Normalize(new Vector3(-0.5f, -1f, -0.4f));
	private Vector3 _sunLightColor = Vector3.One;
	private Vector3 _ambientLightColor = new(0.35f);

	/// <summary>
	/// Initializes a new instance of the <see cref="Scene"/> class.
	/// </summary>
	public Scene()
		: this(new SceneNode())
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Scene"/> class with the specified root node.
	/// </summary>
	/// <param name="root">The root node of the scene graph.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="root"/> is <see langword="null"/>.
	/// </exception>
	public Scene(SceneNode root)
	{
		ArgumentNullException.ThrowIfNull(root);

		_root = root;
	}

	/// <summary>
	/// Gets or sets the root node of the scene graph.
	/// </summary>
	/// <exception cref="ArgumentNullException">
	/// The assigned value is <see langword="null"/>.
	/// </exception>
	public SceneNode Root
	{
		get => _root;
		set
		{
			ArgumentNullException.ThrowIfNull(value);
			_root = value;
		}
	}

	/// <summary>
	/// Gets or sets the direction the sun light travels.
	/// </summary>
	/// <exception cref="ArgumentException">
	/// The assigned value is <see cref="Vector3.Zero"/>.
	/// </exception>
	public Vector3 SunLightDirection
	{
		get => _sunLightDirection;
		set
		{
			if (value == Vector3.Zero)
			{
				throw new ArgumentException("Sun light direction cannot be zero.", nameof(value));
			}

			_sunLightDirection = Vector3.Normalize(value);
		}
	}

	/// <summary>
	/// Gets or sets the color of the sun light.
	/// </summary>
	public Vector3 SunLightColor
	{
		get => _sunLightColor;
		set => _sunLightColor = value;
	}

	/// <summary>
	/// Gets or sets the color of ambient lighting.
	/// </summary>
	public Vector3 AmbientLightColor
	{
		get => _ambientLightColor;
		set => _ambientLightColor = value;
	}

	/// <summary>
	/// Renders the scene using the specified renderer.
	/// </summary>
	/// <param name="renderer">The renderer to draw with.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="renderer"/> is <see langword="null"/>.
	/// </exception>
	public void Render(Renderer renderer)
	{
		ArgumentNullException.ThrowIfNull(renderer);

		ApplyLighting(Root);
		Root.Render(renderer);
	}

	private void ApplyLighting(SceneNode node)
	{
		if (node is MeshNodeBase { Effect: IEffectDirectLight effect })
		{
			effect.AmbientLightColor = AmbientLightColor;
			effect.LightDirection = SunLightDirection;
			effect.LightColor = SunLightColor;
		}

		foreach (SceneNode child in node.Children)
		{
			ApplyLighting(child);
		}
	}
}
