
/// <summary>
/// Taking a Number
/// </summary>
/// 


int number = AskForNumberInRange("Enter a number", 10, 50);
Console.WriteLine($"You entered: {number}");

int AskForNumber(string text)
{
	Console.WriteLine($"{text}: ");

	return Convert.ToInt32(Console.ReadLine());
}

int AskForNumberInRange(string text, int min, int max)
{
	int number;
	do
	{
		number = AskForNumber(text);
	} while (number < min || number > max);
	return number;
}
