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

	private static readonly AssetManager Manager =
		AssetManager.CreateResourceAssetManager(typeof(EffectsAssets).Assembly, "Resources.Effects", false);

	public static Effect LoadEffect(string name, bool skinned = false)
	{
		return Manager.LoadEffect(Nrs.GraphicsDevice, name, skinned ? SkinnedDefines : null);
	}
}
