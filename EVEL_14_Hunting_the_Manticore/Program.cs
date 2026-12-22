//const int maxCityHealth = 15;
//int cityHealth = maxCityHealth;

//const int maxManticoreHealth = 10;
//int manticoreHealth = maxManticoreHealth;

//const int minNumber = 0;
//const int maxNumber = 100;

//int roundNumber = 1;
//int targetDistance = 0;

//int manticoreDistance = AskForNumberInRange("Player 1, enter the Manticore's distance:", minNumber, maxNumber);
//Console.Clear();

//int cannonDamage = 0;

//while (cityHealth > 0 && manticoreHealth > 0)
//{
//	cannonDamage = CalculateCannonDamage(roundNumber);
//	DisplayGameStatus(cannonDamage);

//	targetDistance = AskForNumberInRange("Player 2, it is your turn.", minNumber, maxNumber);

//	int shotResult = ProcessShot(targetDistance, manticoreDistance, cannonDamage, out bool cityDamaged);
//	DisplayShotResult(roundNumber, targetDistance, cannonDamage, shotResult, cityDamaged);

//	roundNumber++;
//}

//DisplayGameOutcome();

//int AskForNumberInRange(string text, int minDistance, int maxDistance)
//{
//	int distance;
//	Console.Write($"{text} ");
//	string? input = Console.ReadLine();
//	while (!int.TryParse(input, out distance) || distance < minDistance || distance > maxDistance)
//	{
//		Console.WriteLine("Invalid input. Please enter a valid number.");
//		input = Console.ReadLine();
//	}

//	return distance;
//}

//int CalculateCannonDamage(int round)
//{
//	int damage;
//	if (round % 3 == 0 && round % 5 == 0)
//	{
//		damage = 10;

//	}
//	else if (round % 3 == 0 || round % 5 == 0)
//	{
//		damage = 3;
//	}
//	else
//	{
//		damage = 1;
//	}

//	return damage;
//}
//void DisplayGameStatus(int cannonDamage)
//{
//	Console.WriteLine($"STATUS: Round {roundNumber}");
//	Console.Write($"City: {cityHealth}/{maxCityHealth} · ");
//	Console.Write($"Manticore: {manticoreHealth}/{maxManticoreHealth} \n");
//	DisplayColoredMessage($"The cannon is expected to deal {cannonDamage} damage this round.", ConsoleColor.DarkYellow);
//	Console.WriteLine();
//}

//void DisplayStatus(int roundNumber, int targetDistance, int cannonDamage)
//{
//	Console.WriteLine($"Round {roundNumber} · Target: {targetDistance} · Damage: {cannonDamage}");
//}

//int ProcessShot(int target, int secret, int damage, out bool cityDamaged)
//{
//	cityDamaged = false;
//	int result;
//	if (target > secret)
//		result = 1;
//	else if (target < secret)
//		result = -1;
//	else
//	{
//		result = 0;
//		manticoreHealth -= damage;
//	}

//	if (manticoreHealth > 0)
//	{
//		cityHealth--;
//		cityDamaged = true;
//	}

//	return result;
//}
//void DisplayShotResult(int round, int target, int damage, int result, bool cityDamaged)
//{
//	DisplayStatus(round, target, damage);
//	if (result > 0)
//		DisplayColoredMessage("OVERSHOT the target!", ConsoleColor.Red);
//	else if (result < 0)
//		DisplayColoredMessage("FELL SHORT of the target!", ConsoleColor.DarkYellow);
//	else
//		DisplayColoredMessage("DIRECT HIT!", ConsoleColor.Green);

//	if (cityDamaged)
//		DisplayColoredMessage("The Manticore damaged the city!", ConsoleColor.Red);

//	Console.WriteLine("\n-------------------------------------------------------------------------------------");
//}

//void DisplayGameOutcome()
//{
//	if (manticoreHealth <= 0)
//	{
//		DisplayColoredMessage("VICTORY - Consolas has been saved!", ConsoleColor.Green);
//	}
//	else if (cityHealth <= 0)
//	{
//		DisplayColoredMessage("DEFEAT - Consolas has fallen!", ConsoleColor.Red);
//	}

//	Console.WriteLine($"The secret distance was {manticoreDistance}");
//}


//void DisplayColoredMessage(string message, ConsoleColor color)
//{
//	Console.ForegroundColor = color;
//	Console.WriteLine(message);
//	Console.ResetColor();
//}
int[] numbers = { 10, 20, 30 };

Change(numbers);

Console.WriteLine(numbers[0]);

void Change(int[] array)
{
	array[0] = 50;

	array = new int[] { 100, 200, 300 };

	array[0] = 500;
}