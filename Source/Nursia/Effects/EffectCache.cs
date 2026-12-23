namespace Nursia.Effects;

internal static class EffectCache
{
	private static readonly BlinnPhongEffect?[] s_blinnPhongEffects = new BlinnPhongEffect?[3];
	private static readonly UnlitEffect?[] s_unlitEffects = new UnlitEffect?[3];
	private static readonly DepthEffect?[] s_depthEffects = new DepthEffect?[3];
	private static TerrainEffect? s_terrainEffect;
	private static WaterEffect? s_waterEffect;
	private static SkyEffect? s_skyEffect;

	public static BlinnPhongEffect GetBlinnPhong(EffectVariant variant)
	{
		int index = (int)variant;
		return s_blinnPhongEffects[index] ??= new BlinnPhongEffect(variant);
	}

	public static UnlitEffect GetUnlit(EffectVariant variant)
	{
		int index = (int)variant;
		return s_unlitEffects[index] ??= new UnlitEffect(variant);
	}

	public static DepthEffect GetDepth(EffectVariant variant)
	{
		if (variant is < EffectVariant.Default or > EffectVariant.Instanced)
		{
			throw new ArgumentOutOfRangeException(nameof(variant));
		}

		int index = (int)variant;
		return s_depthEffects[index] ??= new DepthEffect(variant);
	}

	public static TerrainEffect GetTerrain()
	{
		return s_terrainEffect ??= new TerrainEffect();
	}

	public static WaterEffect GetWater()
	{
		return s_waterEffect ??= new WaterEffect();
	}

	public static SkyEffect GetSky()
	{
		return s_skyEffect ??= new SkyEffect();
	}

	internal static void DisposeAll()
	{
		for (int i = 0; i < s_blinnPhongEffects.Length; ++i)
		{
			s_blinnPhongEffects[i]?.Dispose();
			s_blinnPhongEffects[i] = null;
		}

		for (int i = 0; i < s_unlitEffects.Length; ++i)
		{
			s_unlitEffects[i]?.Dispose();
			s_unlitEffects[i] = null;
		}

		for (int i = 0; i < s_depthEffects.Length; ++i)
		{
			s_depthEffects[i]?.Dispose();
			s_depthEffects[i] = null;
		}

		s_terrainEffect?.Dispose();
		s_terrainEffect = null;
		s_waterEffect?.Dispose();
		s_waterEffect = null;
		s_skyEffect?.Dispose();
		s_skyEffect = null;
	}
}
