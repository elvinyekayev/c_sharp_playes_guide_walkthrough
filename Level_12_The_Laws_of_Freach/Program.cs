//int[] array = new int[]
//{
//	4, 51, -7, 13, -99, 15, -8, 45, 90
//};

//int currentSmallest = int.MaxValue;

//foreach (var item in array)
//{
//	if(item < currentSmallest)
//	currentSmallest = item;
//}

//Console.WriteLine(currentSmallest);

//int[] array = new int[]
//{
//	4, 51, -7, 13, -99, 15, -8, 45, 90
//};

//int total = 0;

//foreach (var item in array)
//{
//	total += item;
//}
//float average = (float)total / array.Length;

//Console.WriteLine(average);
int[,] matrix = new int[3, 3];

for (int row = 0; row < matrix.GetLength(0); row++)
{
	for (int column = 0; column < matrix.GetLength(1); column++)
	{
		if (row == column)
			matrix[row, column] = 10;
		else
			matrix[row, column] = row + column;
	}
}

int total = 0;

foreach (int number in matrix)
{
	if (number == 10)
		continue;

	total += number;
}

Console.WriteLine(matrix[1, 1]);
Console.WriteLine(matrix[2, 1]);
Console.WriteLine(total);