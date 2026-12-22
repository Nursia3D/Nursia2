using System.Globalization;
using Nursia;

namespace RacingGame;

internal sealed class CommandLineOptions
{
	public string? ScreenshotPath { get; private init; }

	public int ScreenshotFrame { get; private init; } = 60;

	public DebugRenderType RenderType { get; private init; } = DebugRenderType.Normal;

	public bool FxaaEnabled { get; private init; } = true;

	public bool Wireframe { get; private init; }

	public bool ShowBoundingSpheres { get; private init; }

	public bool Autopilot { get; private init; }

	public bool HelpRequested { get; private init; }

	public static bool TryParse(
		string[] args,
		out CommandLineOptions? options,
		out string? error)
	{
		options = null;
		error = null;

		string? screenshotPath = null;
		int screenshotFrame = 60;
		DebugRenderType renderType = DebugRenderType.Normal;
		bool fxaaEnabled = true;
		bool wireframe = false;
		bool showBoundingSpheres = false;
		bool autopilot = false;
		bool help = false;

		for (int i = 0; i < args.Length; i++)
		{
			string arg = args[i];

			switch (arg)
			{
				case "--help":
				case "-h":
					help = true;
					break;

				case "--screenshot":
					if (++i >= args.Length)
					{
						error = "--screenshot requires a file path.";
						return false;
					}

					screenshotPath = args[i];
					break;

				case "--frame":
					if (++i >= args.Length
						|| !int.TryParse(args[i], out screenshotFrame)
						|| screenshotFrame < 1)
					{
						error = "--frame requires a positive frame index.";
						return false;
					}

					break;

				case "--render-type":
					if (++i >= args.Length || !TryParseRenderType(args[i], out renderType))
					{
						error = "--render-type requires normal, depth-buffer, or screen-buffer.";
						return false;
					}

					break;

				case "--depth-buffer":
					renderType = DebugRenderType.DepthBuffer;
					break;

				case "--screen-buffer":
					renderType = DebugRenderType.ScreenBuffer;
					break;

				case "--fxaa":
					fxaaEnabled = true;
					break;

				case "--no-fxaa":
					fxaaEnabled = false;
					break;

				case "--wireframe":
					wireframe = true;
					break;

				case "--show-bounding-spheres":
					showBoundingSpheres = true;
					break;

				case "--autopilot":
					autopilot = true;
					break;

				default:
					error = $"Unknown argument: {arg}";
					return false;
			}
		}

		options = new CommandLineOptions
		{
			ScreenshotPath = screenshotPath,
			ScreenshotFrame = screenshotFrame,
			RenderType = renderType,
			FxaaEnabled = fxaaEnabled,
			Wireframe = wireframe,
			ShowBoundingSpheres = showBoundingSpheres,
			Autopilot = autopilot,
			HelpRequested = help
		};
		return true;
	}

	public static void PrintUsage()
	{
		Console.Error.WriteLine(
			"Usage: [options]\n" +
			"  --screenshot <file>  Render, save a PNG and exit.\n" +
			"  --frame <n>          Frame index to capture with --screenshot (default 60).\n" +
			"  --autopilot          Drive the car automatically around the track.\n" +
			"  --fxaa / --no-fxaa   Enable or disable FXAA (enabled by default).\n" +
			"  --render-type normal|depth-buffer|screen-buffer\n" +
			"                       Select the debug render view.\n" +
			"  --depth-buffer       Shorthand for --render-type depth-buffer.\n" +
			"  --screen-buffer      Shorthand for --render-type screen-buffer.\n" +
			"  --wireframe          Enable wireframe rendering.\n" +
			"  --show-bounding-spheres\n" +
			"                       Draw bounding spheres.\n" +
			"  --help               Show this message.");
	}

	private static bool TryParseRenderType(string value, out DebugRenderType renderType)
	{
		switch (value.ToLowerInvariant())
		{
			case "normal":
				renderType = DebugRenderType.Normal;
				return true;
			case "depth-buffer":
			case "depthbuffer":
			case "depth":
				renderType = DebugRenderType.DepthBuffer;
				return true;
			case "screen-buffer":
			case "screenbuffer":
			case "screen":
				renderType = DebugRenderType.ScreenBuffer;
				return true;
			default:
				renderType = DebugRenderType.Normal;
				return false;
		}
	}
}
