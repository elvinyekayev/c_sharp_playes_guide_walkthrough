
ChestState currentState = ChestState.Locked;

while (true)
{
	DisplayChestState(currentState);

	string command = AskForCommand();

	currentState = ProcessCommand(command, currentState);
}

void DisplayChestState(ChestState state)
{
	if (state == ChestState.Locked)
	{
		DisplayColoredMessage("The chest is locked. ", ConsoleColor.Red, false);
	}
	else if (state == ChestState.Closed)
	{
		DisplayColoredMessage("The chest is unlocked. ", ConsoleColor.DarkYellow, false);
	}
	else if (state == ChestState.Open)
	{
		DisplayColoredMessage("The chest is open. ", ConsoleColor.Green, false);
	}
}

string AskForCommand()
{
	Console.Write("What do you want to do? ");

	string command = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;

	return command;
}

ChestState ProcessCommand(string command, ChestState state)
{
	if (command == "open" && state == ChestState.Closed)
		state = ChestState.Open;
	else if (command == "close" && state == ChestState.Open)
		state = ChestState.Closed;
	else if (command == "lock" && state == ChestState.Closed)
		state = ChestState.Locked;
	else if (command == "unlock" && state == ChestState.Locked)
		state = ChestState.Closed;
	else if (command is "open" or "close" or "lock" or "unlock")
		DisplayColoredMessage("This action is not allowed.", ConsoleColor.DarkYellow, true);
	else
		DisplayColoredMessage("Invalid command.", ConsoleColor.Red, true);

	return state;
}

void DisplayColoredMessage(string message, ConsoleColor color, bool newLine = true)
{
	Console.ForegroundColor = color;
	if (newLine)
		Console.WriteLine(message);
	else
		Console.Write(message);
	Console.ResetColor();
}

enum ChestState
{
	Open,
	Closed,
	Locked
}

