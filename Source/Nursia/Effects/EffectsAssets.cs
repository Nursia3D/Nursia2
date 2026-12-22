using AssetManagementBase;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia.Effects;

internal static class EffectsAssets
{
	private static readonly AssetManager Manager =
		AssetManager.CreateResourceAssetManager(typeof(EffectsAssets).Assembly, "Resources.Effects", false);

	public static Effect LoadEffect(string name)
	{
		return Manager.LoadEffect(Nrs.GraphicsDevice, name);
	}
}
