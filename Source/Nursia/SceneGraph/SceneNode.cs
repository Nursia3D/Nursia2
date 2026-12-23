using Microsoft.Xna.Framework;
using Nursia.Graphics;

namespace Nursia.SceneGraph;

/// <summary>
/// Base class for nodes in a scene graph hierarchy.
/// </summary>
public class SceneNode
{
	private readonly List<SceneNode> _children = [];
	private Matrix _localTransform = Matrix.Identity;
	private Matrix _globalTransform = Matrix.Identity;
	private bool _isGlobalTransformDirty = true;

	/// <summary>
	/// Initializes a new instance of the <see cref="SceneNode"/> class.
	/// </summary>
	public SceneNode()
	{
	}

	/// <summary>
	/// Gets the parent node, or <see langword="null"/> for a root node.
	/// </summary>
	public SceneNode? Parent { get; internal set; }

	/// <summary>
	/// Gets or sets the flags describing this node.
	/// </summary>
	public SceneNodeFlags Flags { get; set; } = SceneNodeFlags.None;

	/// <summary>
	/// Gets or sets the user-defined data associated with this node.
	/// </summary>
	public object? Tag { get; set; }

	/// <summary>
	/// Gets the child nodes.
	/// </summary>
	public IReadOnlyList<SceneNode> Children => _children;

	/// <summary>
	/// Gets or sets the transform relative to the parent node.
	/// </summary>
	public Matrix LocalTransform
	{
		get => _localTransform;
		set
		{
			_localTransform = value;
			InvalidateGlobalTransform();
		}
	}

	/// <summary>
	/// Gets the transform in world space.
	/// </summary>
	public Matrix GlobalTransform
	{
		get
		{
			if (_isGlobalTransformDirty)
			{
				_globalTransform = Parent is null
					? _localTransform
					: _localTransform * Parent.GlobalTransform;
				_isGlobalTransformDirty = false;
			}

			return _globalTransform;
		}
	}

	/// <summary>
	/// Renders this node and its children using the specified renderer.
	/// </summary>
	/// <param name="renderer">The renderer to draw with.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="renderer"/> is <see langword="null"/>.
	/// </exception>
	public virtual void Render(Renderer renderer)
	{
		ArgumentNullException.ThrowIfNull(renderer);

		foreach (SceneNode child in _children)
		{
			child.Render(renderer);
		}
	}

	/// <summary>
	/// Adds a child node to this node.
	/// </summary>
	/// <param name="node">The node to add.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="node"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Adding the node would create a cycle in the scene graph.
	/// </exception>
	public void AddChild(SceneNode node)
	{
		ArgumentNullException.ThrowIfNull(node);

		if (ReferenceEquals(node, this) || IsAncestorOf(node))
		{
			throw new InvalidOperationException("Adding the node would create a cycle in the scene graph.");
		}

		if (ReferenceEquals(node.Parent, this))
		{
			return;
		}

		node.Parent?.RemoveChild(node);

		node.Parent = this;
		_children.Add(node);
		node.InvalidateGlobalTransform();
	}

	/// <summary>
	/// Removes a child node from this node.
	/// </summary>
	/// <param name="node">The node to remove.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="node"/> is <see langword="null"/>.
	/// </exception>
	public void RemoveChild(SceneNode node)
	{
		ArgumentNullException.ThrowIfNull(node);

		if (!_children.Remove(node))
		{
			return;
		}

		node.Parent = null;
		node.InvalidateGlobalTransform();
	}

	private bool IsAncestorOf(SceneNode node)
	{
		for (SceneNode? current = Parent; current is not null; current = current.Parent)
		{
			if (ReferenceEquals(current, node))
			{
				return true;
			}
		}

		return false;
	}

	private void InvalidateGlobalTransform()
	{
		_isGlobalTransformDirty = true;

		foreach (SceneNode child in _children)
		{
			child.InvalidateGlobalTransform();
		}
	}
}
