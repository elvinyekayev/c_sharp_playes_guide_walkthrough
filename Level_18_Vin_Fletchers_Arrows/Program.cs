
//using System.Globalization;

//Arrow arrow = new Arrow(GetArrowheadType(), GetFletchingType(), GetLength());

//Console.WriteLine("Total Cost:");
//Console.ForegroundColor = ConsoleColor.Green;
//Console.WriteLine($"{arrow.GetCost():0.00} gold.");
//Console.ResetColor();

//Console.WriteLine("Please enter any key...");
//Console.ReadKey(true);

//ArrowheadType GetArrowheadType()
//{
//	ArrowheadType arrowheadType;
//	Console.Write("Enter the Arrowhead Type:(Steel, Wood, Obsidian): ");
//	bool isValid;
//	do
//	{
//		string? input = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;
//		isValid = Enum.TryParse(input, ignoreCase: true, out arrowheadType) && !int.TryParse(input, out _) && Enum.IsDefined(arrowheadType);
//		if (!isValid)
//			Console.Write("Invalid choice. Try again: ");
//	} while (!isValid);

//	return arrowheadType;
//}

//FletchingType GetFletchingType()
//{
//	FletchingType fletchingType;
//	Console.Write("Enter the Fletching Type (Plastic, TurkeyFeathers, GooseFeathers): ");
//	bool isValid;
//	do
//	{
//		string? input = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;
//		isValid = Enum.TryParse(input, ignoreCase: true, out fletchingType) && !int.TryParse(input, out _) && Enum.IsDefined(fletchingType);
//		if (!isValid)
//			Console.Write("Invalid choice. Try again: ");
//	} while (!isValid);
//	return fletchingType;
//}

//float GetLength()
//{
//	Console.Write("Enter the length of arrow (60-100): ");
//	while (true)
//	{
//		string? input = Console.ReadLine()?.Trim();
//		if (!float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out float length))
//		{
//			Console.Write("Invalid choice. Try again: ");
//			continue;
//		}
//		if (float.IsNaN(length) || float.IsInfinity(length))
//		{
//			Console.Write("Invalid choice. Try again: ");
//			continue;
//		}
//		if (length < 60f || length > 100f)
//		{
//			Console.Write("Invalid length. Enter a value between 60 and 100: ");
//			continue;
//		}

//		return length;
//	}
//}

//enum ArrowheadType
//{
//	Steel,
//	Wood,
//	Obsidian
//}


//enum FletchingType
//{
//	Plastic,
//	TurkeyFeathers,
//	GooseFeathers
//}

//class Arrow
//{
//	public ArrowheadType _arrowhead;
//	public FletchingType _fletching;
//	public float _length;

//	public Arrow(ArrowheadType arrowhead, FletchingType fletching, float length)
//	{
//		_arrowhead = arrowhead;
//		_fletching = fletching;
//		_length = length;
//	}

//	public float GetCost()
//	{
//		int arrowheadCost = _arrowhead switch
//		{
//			ArrowheadType.Steel => 10,
//			ArrowheadType.Wood => 3,
//			ArrowheadType.Obsidian => 5,
//			_ => 0
//		};

//		int fletchingCost = _fletching switch
//		{
//			FletchingType.Plastic => 10,
//			FletchingType.TurkeyFeathers => 5,
//			FletchingType.GooseFeathers => 3,
//			_ => 0
//		};

//		float shaftCost = _length * 0.05f;

//		return arrowheadCost + fletchingCost + shaftCost;
//	}
//}

Player a = new();
Player b = a;
Player c = new(50);

b.Increase(c.points);
c = b;
c.Increase(10);

Console.WriteLine(a.points);
Console.WriteLine(b.points);
Console.WriteLine(c.points);

class Player
{
	public int points = 5;

	public Player() : this(100)
	{
		points += 20;
	}

	public Player(int points)
	{
		this.points += points;
	}

	public void Increase(int points)
	{
		this.points += points;
	}
}