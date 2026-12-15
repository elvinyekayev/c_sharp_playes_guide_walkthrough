int[] numbers = new int[5];

for (int i = 0; i < numbers.Length; i++)
{
	Console.WriteLine($"Enter number {i + 1}:");
	int input = Convert.ToInt32(Console.ReadLine());
	numbers[i] = input;
}

int[] numbersCopy = new int[5];

for (int i = 0; i < numbersCopy.Length; i++)
{
	numbersCopy[i] = numbers[i];
	Console.WriteLine($"Copied number {i + 1}: {numbersCopy[i]}");
}

Console.Write("Numbers :");
foreach (var number in numbers)
{
	Console.Write($"{number},");
}
Console.WriteLine();

Console.Write("Copied array :");
foreach (var item in numbersCopy)
{
	Console.Write($"{item},");
}

