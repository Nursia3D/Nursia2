using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Nursia.SceneGraph;
using Nursia.SceneGraph.Primitives;
using Xunit;

namespace Nursia.Tests;

public sealed class PrimitiveNodeTests
{
	private sealed class TestPrimitiveNode : PrimitiveNodeBase
	{
		public TestPrimitiveNode(bool cullClockwise = false)
			: base(cullClockwise)
		{
		}

		public int CreateCount { get; private set; }

		protected override DrModelMeshPart CreateMesh()
		{
			++CreateCount;
			return new DrModelMeshPart();
		}
	}

	[Fact]
	public void BaseClasses_AreAbstract()
	{
		Assert.True(typeof(MeshNodeBase).IsAbstract);
		Assert.True(typeof(PrimitiveNodeBase).IsAbstract);
	}

	[Fact]
	public void PrimitiveNodeBase_CreatesMeshLazilyAndReusesIt()
	{
		var node = new TestPrimitiveNode();

		Assert.Equal(0, node.CreateCount);

		DrModelMeshPart first = node.Mesh;
		Assert.Equal(1, node.CreateCount);
		Assert.Same(first, node.Mesh);
		Assert.Equal(1, node.CreateCount);
		Assert.Equal(SceneNodeFlags.Renderable, node.Flags);
	}

	[Fact]
	public void SetDirty_RecreatesMeshOnNextAccess()
	{
		var node = new TestPrimitiveNode();
		DrModelMeshPart first = node.Mesh;

		node.SetDirty();
		DrModelMeshPart second = node.Mesh;

		Assert.Equal(2, node.CreateCount);
		Assert.NotSame(first, second);
	}

	[Fact]
	public void CullClockwiseChange_RecreatesMeshOnNextAccess()
	{
		var node = new TestPrimitiveNode();
		_ = node.Mesh;

		node.CullClockwise = true;
		_ = node.Mesh;

		Assert.True(node.CullClockwise);
		Assert.Equal(2, node.CreateCount);
	}

	[Fact]
	public void PrimitiveNode_MeshAccessWithoutGame_Throws()
	{
		var node = new BoxNode(new Vector3(1f));

		Assert.Throws<InvalidOperationException>(() => _ = node.Mesh);
	}

	[Fact]
	public void BoxNode_StoresProperties()
	{
		var node = new BoxNode(new Vector3(2f, 3f, 4f));

		Assert.Equal(new Vector3(2f, 3f, 4f), node.Size);
		Assert.False(node.CullClockwise);
	}

	[Theory]
	[InlineData(typeof(PlaneNode))]
	[InlineData(typeof(BoxNode))]
	[InlineData(typeof(SphereNode))]
	[InlineData(typeof(CylinderNode))]
	[InlineData(typeof(ConeNode))]
	[InlineData(typeof(CapsuleNode))]
	[InlineData(typeof(TorusNode))]
	public void PrimitiveNode_DerivesFromPrimitiveNodeBase(Type type)
	{
		Assert.True(type.IsSubclassOf(typeof(PrimitiveNodeBase)));
	}
}
