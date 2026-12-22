using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nursia;

internal static class Resources
{
	private static Texture2D? _whiteTexture;

	public static Texture2D WhiteTexture
	{
		get
		{
			if (_whiteTexture is null)
			{
				GraphicsDevice device = Nrs.GraphicsDevice;
				_whiteTexture = new Texture2D(device, 1, 1);
				_whiteTexture.SetData(new[] { Color.White });
			}

			return _whiteTexture;
		}
	}
}
