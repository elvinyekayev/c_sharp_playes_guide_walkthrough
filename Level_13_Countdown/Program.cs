int number = 10;

CountdownNumber(number);

void CountdownNumber(int number)
{
	if (number < 1)
		return;
	Console.WriteLine(number);
	CountdownNumber(number - 1);
}

