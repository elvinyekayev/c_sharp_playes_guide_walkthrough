PrintNumbers(3);

void PrintNumbers(int number)
{
	if (number <= 0)
		return;

	Console.WriteLine(number);

	PrintNumbers(number - 1);

	Console.WriteLine(number);
}