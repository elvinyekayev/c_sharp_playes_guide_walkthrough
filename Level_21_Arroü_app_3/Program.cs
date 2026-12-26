
//using System.Globalization;

//int selectedArrowType = GetArrowType();

//Arrow arrow = selectedArrowType switch
//{
//    1 => Arrow.CreateEliteArrow(),
//    2 => Arrow.CreateBeginnerArrow(),
//    3 => Arrow.CreateMarksmanArrow(),
//    4 => CreateCustomArrow(),
//    _ => throw new InvalidOperationException("Invalid arrow type.")
//};


//Console.WriteLine("Total Cost:");
//Console.ForegroundColor = ConsoleColor.Green;
//Console.WriteLine($"{arrow.GetCost():0.00} gold.");
//Console.ResetColor();

//Console.WriteLine("Please enter any key...");
//Console.ReadKey(true);

//int GetArrowType() {
//Console.Write("""
//Select an arrow type: 
//1.Elite Arrow
//2.Beginner Arrow
//3.Marksman Arrow
//4.Custom Arrow
//Enter your choice:
//""");

//    while (true)
//    {
//        string? input = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;
//        if (!int.TryParse(input, out int choice) || choice < 1 || choice > 4)
//        {
//            Console.Write("Invalid choice. Try again: ");
//            continue;
//        }

//        return choice;
//    }
//}

//Arrow CreateCustomArrow() {
//    ArrowheadType arrowhead = GetArrowheadType();
//    FletchingType fletching = GetFletchingType();
//    float length = GetLength();

//    return new Arrow(arrowhead, fletching, length);
//}

//ArrowheadType GetArrowheadType()
//{
//    ArrowheadType arrowheadType;
//    Console.Write("Enter the Arrowhead Type:(Steel, Wood, Obsidian): ");
//    bool isValid;
//    do
//    {
//        string? input = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;
//        isValid = Enum.TryParse(input, ignoreCase: true, out arrowheadType) && !int.TryParse(input, out _) && Enum.IsDefined(arrowheadType);
//        if (!isValid)
//            Console.Write("Invalid choice. Try again: ");
//    } while (!isValid);

//    return arrowheadType;
//}

//FletchingType GetFletchingType()
//{
//    FletchingType fletchingType;
//    Console.Write("Enter the Fletching Type (Plastic, TurkeyFeathers, GooseFeathers): ");
//    bool isValid;
//    do
//    {
//        string? input = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;
//        isValid = Enum.TryParse(input, ignoreCase: true, out fletchingType) && !int.TryParse(input, out _) && Enum.IsDefined(fletchingType);
//        if (!isValid)
//            Console.Write("Invalid choice. Try again: ");
//    } while (!isValid);
//    return fletchingType;
//}

//float GetLength()
//{
//    Console.Write("Enter the length of arrow (60-100): ");
//    while (true)
//    {
//        string? input = Console.ReadLine()?.Trim();
//        if (!float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out float length))
//        {
//            Console.Write("Invalid choice. Try again: ");
//            continue;
//        }
//        if (float.IsNaN(length) || float.IsInfinity(length))
//        {
//            Console.Write("Invalid choice. Try again: ");
//            continue;
//        }
//        if (length < 60f || length > 100f)
//        {
//            Console.Write("Invalid length. Enter a value between 60 and 100: ");
//            continue;
//        }

//        return length;
//    }
//}

//enum ArrowheadType
//{
//    Steel,
//    Wood,
//    Obsidian
//}

//enum FletchingType
//{
//    Plastic,
//    TurkeyFeathers,
//    GooseFeathers
//}

//class Arrow
//{
//    public ArrowheadType ArrowHead { get; private set; }
//    public FletchingType Fletching { get; private set; }
//    public float Length { get; private set; }

//    public Arrow(ArrowheadType arrowhead, FletchingType fletching, float length)
//    {
//        ArrowHead = arrowhead;
//        Fletching = fletching;
//        Length = length;
//    }

//    public float GetCost()
//    {
//        int arrowheadCost = ArrowHead switch
//        {
//            ArrowheadType.Steel => 10,
//            ArrowheadType.Wood => 3,
//            ArrowheadType.Obsidian => 5,
//            _ => 0
//        };

//        int fletchingCost = Fletching switch
//        {
//            FletchingType.Plastic => 10,
//            FletchingType.TurkeyFeathers => 5,
//            FletchingType.GooseFeathers => 3,
//            _ => 0
//        };

//        float shaftCost = Length * 0.05f;

//        return arrowheadCost + fletchingCost + shaftCost;
//    }

//    public static Arrow CreateEliteArrow() => new Arrow(ArrowheadType.Steel, FletchingType.Plastic, 95f);
//    public static Arrow CreateBeginnerArrow() => new Arrow(ArrowheadType.Wood, FletchingType.GooseFeathers, 75f);
//    public static Arrow CreateMarksmanArrow() => new Arrow(ArrowheadType.Steel, FletchingType.GooseFeathers, 65f);
//}


Player? first = new Player();
Player? second = first;

first.Name ??= "Steve";

first = null;

string a = first?.Name ?? "Unknown";
string b = second?.Name ?? "Unknown";

second!.Name ??= "Alex";

Console.WriteLine($"{a}, {b}, {second.Name}");

class Player
{
    public string? Name { get; set; }
}