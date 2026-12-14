Console.Write("User 1, enter a number between 0 and 100: ");
int secretNumber = int.Parse(Console.ReadLine());
while (secretNumber < 0 || secretNumber > 100)
{
	Console.Write("Invalid input. Please enter a number between 0 and 100: ");
	secretNumber = int.Parse(Console.ReadLine());
}

Console.Clear();

do
{
	Console.Write("User 2, guess the number: ");
	int guess = int.Parse(Console.ReadLine());
	if (guess < secretNumber)
	{
		Console.WriteLine("Too low! Try again.");
	}
	else if (guess > secretNumber)
	{
		Console.WriteLine("Too high! Try again.");
	}
	else
	{
		Console.WriteLine("Congratulations! You've guessed the number!");
		break;
	}
} while (true);
