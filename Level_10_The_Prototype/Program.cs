
int secretNumber = AskForNumberInRange("User 1, enter a number between 0 and 100: ", 0, 100);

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

Console.Clear();
Console.WriteLine("User 2. Guess the number");

string result = AskForNumber();

Console.WriteLine(result);

string AskForNumber(){
do{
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
			return"Congratulations! You've guessed the number!";
		}
	} while (true);
}

