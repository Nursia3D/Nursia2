using Primitives;

string? screenshotPath = null;
int screenshotFrame = 10;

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

		default:
			Console.Error.WriteLine($"Unknown argument: {args[i]}");
			return 1;
	}
}

using var game = new PrimitivesGame(screenshotPath, screenshotFrame);
game.Run();
return 0;
