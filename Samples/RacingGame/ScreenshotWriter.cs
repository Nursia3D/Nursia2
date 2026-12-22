using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RacingGame;

internal static class ScreenshotWriter
{
	public static void Save(GraphicsDevice graphicsDevice, string path)
	{
		ArgumentNullException.ThrowIfNull(graphicsDevice);
		ArgumentNullException.ThrowIfNull(path);

		int width = graphicsDevice.PresentationParameters.BackBufferWidth;
		int height = graphicsDevice.PresentationParameters.BackBufferHeight;
		var pixels = new Color[width * height];
		graphicsDevice.GetBackBufferData(pixels);

		using var texture = new Texture2D(graphicsDevice, width, height);
		texture.SetData(pixels);

		string fullPath = Path.GetFullPath(path);
		string? directory = Path.GetDirectoryName(fullPath);

		if (!string.IsNullOrEmpty(directory))
		{
			Directory.CreateDirectory(directory);
		}

		using FileStream stream = File.Create(fullPath);
		texture.SaveAsPng(stream, width, height);
	}
}
