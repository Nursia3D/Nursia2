using DigitalRiseModel;

namespace Nursia.SceneGraph.Primitives;

/// <summary>
/// Base class for scene nodes that render a DigitalRiseModel primitive.
/// </summary>
public abstract class PrimitiveNodeBase : MeshNodeBase
{
	private DrModelMeshPart? _mesh;
	private bool _isDirty = true;
	private bool _cullClockwise;

	/// <summary>
	/// Initializes a new instance of the <see cref="PrimitiveNodeBase"/> class.
	/// </summary>
	/// <param name="cullClockwise">Whether to emit counter-clockwise front faces.</param>
	protected PrimitiveNodeBase(bool cullClockwise = false)
	{
		_cullClockwise = cullClockwise;
	}

	/// <summary>
	/// Gets or sets whether the primitive emits counter-clockwise front faces.
	/// </summary>
	public bool CullClockwise
	{
		get => _cullClockwise;
		set
		{
			if (_cullClockwise == value)
			{
				return;
			}

			_cullClockwise = value;
			SetDirty();
		}
	}

	/// <inheritdoc/>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Nrs.Game"/> has not been set.
	/// </exception>
	public override DrModelMeshPart Mesh
	{
		get
		{
			if (_isDirty)
			{
				_mesh?.Dispose();
				_mesh = CreateMesh();
				_isDirty = false;
			}

			return _mesh!;
		}
	}

	/// <summary>
	/// Marks the mesh for recreation on the next access to <see cref="Mesh"/>.
	/// </summary>
	public void SetDirty()
	{
		_isDirty = true;
	}

	/// <summary>
	/// Creates the primitive mesh part.
	/// </summary>
	/// <returns>The created mesh part.</returns>
	protected abstract DrModelMeshPart CreateMesh();
}
