using Terrain;

string? screenshotPath = null;
int screenshotFrame = 10;
CameraOptions? cameraOptions = null;
bool showTerrainLods = false;
bool wireframe = false;
bool showBoundingSpheres = false;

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
	showBoundingSpheres);
game.Run();
return 0;
