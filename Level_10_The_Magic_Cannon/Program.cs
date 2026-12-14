
for (int i = 1; i <= 100; i++)
{
	if (i % 3 == 0 && i % 5 == 0)
	{
		Console.ForegroundColor = ConsoleColor.Blue;
		Console.WriteLine($"{i}: Electric and Fire");
		Console.ResetColor();
	}
	else if (i % 3 == 0)
	{
		Console.ForegroundColor = ConsoleColor.Red;
		Console.WriteLine($"{i}: Fire");
		Console.ResetColor();
	}
	else if (i % 5 == 0)
	{
		Console.ForegroundColor = ConsoleColor.Yellow;
		Console.WriteLine($"{i}: Electric");
		Console.ResetColor();
	}
	else
	{
		Console.WriteLine($"{i}: Normal");
	}
}

