using Nursia.Graphics;

namespace Nursia.SceneGraph;

/// <summary>
/// Root container for a scene graph.
/// </summary>
public class Scene
{
	private SceneNode _root;
	private RenderEnvironment _environment = new();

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
	/// Gets or sets the render environment used by the scene.
	/// </summary>
	/// <exception cref="ArgumentNullException">
	/// The assigned value is <see langword="null"/>.
	/// </exception>
	public RenderEnvironment Environment
	{
		get => _environment;
		set
		{
			ArgumentNullException.ThrowIfNull(value);
			_environment = value;
		}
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

		renderer.DrawSky();
		Root.Render(renderer);
	}
}
