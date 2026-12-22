using Character;

if (!CommandLineOptions.TryParse(args, out CommandLineOptions? options, out string? error))
{
	Console.Error.WriteLine(error);
	CommandLineOptions.PrintUsage();
	return 1;
}

if (options!.HelpRequested)
{
	CommandLineOptions.PrintUsage();
	return 0;
}

using var game = new CharacterGame(options);
game.Run();
return 0;
