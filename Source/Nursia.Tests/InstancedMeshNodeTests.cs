using System.Reflection;
using DigitalRiseModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Nursia.Effects;
using Nursia.Graphics;
using Nursia.SceneGraph;
using Xunit;

namespace Nursia.Tests;

public sealed class InstancedMeshNodeTests
{
	[Fact]
	public void Constructor_WithNullPart_Throws()
	{
		Assert.Throws<ArgumentNullException>(() => new InstancedMeshNode(null!));
	}

	[Fact]
	public void Constructor_WithSkinnedPart_Throws()
	{
		var part = new DrModelMeshPart
		{
			Skin = new DrSkin()
		};

		Assert.Throws<ArgumentException>(() => new InstancedMeshNode(part));
	}

	[Fact]
	public void Constructor_CreatesInstancedEffect_RequiresGame()
	{
		Assert.Throws<InvalidOperationException>(() => new InstancedMeshNode(new DrModelMeshPart()));
	}

	[Fact]
	public void Properties_HaveExpectedTypes()
	{
		Assert.Equal(
			typeof(DrModelMeshPart),
			typeof(InstancedMeshNode).GetProperty(nameof(InstancedMeshNode.Part))!.PropertyType);
		Assert.Equal(
			typeof(List<Matrix>),
			typeof(InstancedMeshNode).GetProperty(nameof(InstancedMeshNode.Instances))!.PropertyType);
		Assert.Equal(
			typeof(BaseEffect),
			typeof(InstancedMeshNode).GetProperty(nameof(InstancedMeshNode.Effect))!.PropertyType);
		Assert.True(typeof(IDisposable).IsAssignableFrom(typeof(InstancedMeshNode)));
	}

	[Fact]
	public void Renderer_ExposesEnqueueInstancedPart()
	{
		MethodInfo? method = typeof(Renderer).GetMethod(nameof(Renderer.EnqueueInstancedPart));

		Assert.NotNull(method);
		Assert.Equal(typeof(void), method!.ReturnType);
		Assert.Equal(
			new[] { typeof(DrModelMeshPart), typeof(Matrix), typeof(BaseEffect), typeof(IReadOnlyList<Matrix>) },
			method.GetParameters().Select(parameter => parameter.ParameterType).ToArray());
	}
}
