using System.Collections.Generic;
using AssetManagementBase;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

internal static class EffectsAssets
{
	private static readonly Dictionary<string, string> SkinnedDefines = new()
	{
		["SKINNED"] = "1"
	};

	private static readonly Dictionary<string, string> InstancedDefines = new()
	{
		["INSTANCED"] = "1"
	};

	private static readonly AssetManager Manager =
		AssetManager.CreateResourceAssetManager(typeof(EffectsAssets).Assembly, "Resources.Effects", false);

	public static Effect LoadEffect(string name, EffectVariant variant = EffectVariant.Default)
	{
		Dictionary<string, string>? defines = variant switch
		{
			EffectVariant.Default => null,
			EffectVariant.Skinned => SkinnedDefines,
			EffectVariant.Instanced => InstancedDefines,
			_ => throw new System.ArgumentOutOfRangeException(nameof(variant), variant, "Unknown effect variant.")
		};
		return Manager.LoadEffect(Nrs.GraphicsDevice, name, defines);
	}
}
