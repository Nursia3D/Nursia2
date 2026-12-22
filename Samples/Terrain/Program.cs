using Nursia;
using Terrain;

string? screenshotPath = null;
int screenshotFrame = 10;
CameraOptions? cameraOptions = null;
bool showTerrainLods = false;
bool wireframe = false;
bool showBoundingSpheres = false;
bool fxaaEnabled = true;
DebugRenderType renderType = DebugRenderType.Normal;

for (int i = 0; i < args.Length; i++)
{
	switch (args[i])
	{
		case "--screenshot":
			if (++i >= args.Length)
			{
				Console.Error.WriteLine("--screenshot requires a file path.");
				return 1;
			}

			screenshotPath = args[i];
			break;

		case "--frame":
			if (++i >= args.Length || !int.TryParse(args[i], out screenshotFrame) || screenshotFrame < 0)
			{
				Console.Error.WriteLine("--frame requires a non-negative frame index.");
				return 1;
			}

			break;

		case "--camera":
			if (++i >= args.Length || !CameraOptions.TryParse(args[i], out CameraOptions parsedCamera))
			{
				Console.Error.WriteLine(
					"--camera requires X,Y,Z,Yaw,Pitch,Roll (coordinates in world units, angles in degrees).");
				return 1;
			}

			cameraOptions = parsedCamera;
			break;

		case "--terrain-lods":
			showTerrainLods = true;
			break;

		case "--wireframe":
			wireframe = true;
			break;

		case "--show-bounding-spheres":
			showBoundingSpheres = true;
			break;

		case "--fxaa":
			fxaaEnabled = true;
			break;

		case "--no-fxaa":
			fxaaEnabled = false;
			break;

		case "--render-type":
			if (++i >= args.Length || !TryParseRenderType(args[i], out renderType))
			{
				Console.Error.WriteLine(
					"--render-type requires normal, depth-buffer, or screen-buffer.");
				return 1;
			}

			break;

		case "--depth-buffer":
			renderType = DebugRenderType.DepthBuffer;
			break;

		case "--screen-buffer":
			renderType = DebugRenderType.ScreenBuffer;
			break;

		default:
			Console.Error.WriteLine($"Unknown argument: {args[i]}");
			return 1;
	}
}

using var game = new TerrainGame(
	screenshotPath,
	screenshotFrame,
	cameraOptions,
	showTerrainLods,
	wireframe,
	showBoundingSpheres,
	renderType,
	fxaaEnabled);
game.Run();
return 0;

static bool TryParseRenderType(string value, out DebugRenderType renderType)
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
