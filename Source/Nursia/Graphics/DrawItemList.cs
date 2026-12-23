using Nursia.Effects;
using Nursia.Materials;

namespace Nursia.Graphics;

internal sealed class DrawItemList
{
	private sealed class DrawItemComparer : IComparer<DrawItem>
	{
		public static readonly DrawItemComparer Instance = new();

		private DrawItemComparer()
		{
		}

		public int Compare(DrawItem x, DrawItem y)
		{
			return x.Effect!.Id.CompareTo(y.Effect!.Id);
		}
	}

	private readonly List<DrawItem> _items = [];

	public int Count => _items.Count;

	private static BaseEffect GetMaterialEffect(IMaterial material, EffectVariant variant)
	{
		BaseEffect effect = material.GetEffect(variant);
		if (effect is null)
		{
			throw new InvalidOperationException("The material returned a null effect.");
		}

		if (effect.Variant != variant)
		{
			throw new InvalidOperationException(
				$"The material returned an effect with variant '{effect.Variant}' for a '{variant}' draw.");
		}

		return effect;
	}

	public void Add(DrawItem item)
	{
		_items.Add(item);
	}

	public void Clear()
	{
		_items.Clear();
	}

	public List<DrawItem>.Enumerator GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	public void Prepare(bool depthPass)
	{
		for (int i = 0; i < _items.Count; ++i)
		{
			DrawItem item = _items[i];
			BaseEffect effect = depthPass
				? GetDepthEffect(item)
				: GetMaterialEffect(item.Material, item.Variant);
			_items[i] = item with { Effect = effect };
		}

		_items.Sort(DrawItemComparer.Instance);
	}

	private static BaseEffect GetDepthEffect(DrawItem item)
	{
		if (item.InstanceTransforms is not null)
		{
			return EffectCache.GetDepth(EffectVariant.Instanced);
		}

		if (item.SkinTransforms is not null)
		{
			return EffectCache.GetDepth(EffectVariant.Skinned);
		}

		return EffectCache.GetDepth(EffectVariant.Default);
	}
}
