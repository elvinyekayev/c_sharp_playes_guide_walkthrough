
int secretNumber = AskForNumberInRange("User 1, enter a number between 0 and 100: ", 0, 100);

Console.Clear();

int guess = AskForNumber("User 2, try to guess the number!");

do
{
	if (guess < secretNumber)
	{
		Console.Write("Too low! ");
		guess = AskForNumber("Try again");
	}
	else if (guess > secretNumber)
	{
		Console.Write("Too high! ");
		guess = AskForNumber("Try again");
	}
	else
	{
		Console.WriteLine($"Congratulations! You guessed the number {secretNumber}!\n\n");
		break;
	}
} while (true);


int AskForNumberInRange(string prompt, int min, int max)
{
	int number;
	while (true)
	{
		Console.Write(prompt);
		if (int.TryParse(Console.ReadLine(), out number) && number >= min && number <= max)
		{
			return number;
		}
		Console.WriteLine($"Invalid input. Please enter a number between {min} and {max}.");
	}
}

int AskForNumber(string text)
{
	Console.WriteLine($"{text}: ");

	return Convert.ToInt32(Console.ReadLine());
}


