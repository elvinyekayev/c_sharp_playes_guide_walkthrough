//Console.Title = "Defense of Consolas";

//Console.Write("Enter the Target Row:");
//int targetRow = Convert.ToInt32(Console.ReadLine()); 
//Console.Write("Enter the Target Column: ");
//int targetColumn = Convert.ToInt32(Console.ReadLine()); 

//Console.ForegroundColor = ConsoleColor.Green;

//Console.WriteLine("Deploy to:");
//Console.WriteLine($"({targetRow}, {targetColumn - 1})");
//Console.WriteLine($"({targetRow - 1}, {targetColumn})");
//Console.WriteLine($"({targetRow}, {targetColumn + 1})");
//Console.WriteLine($"({targetRow + 1}, {targetColumn})");

//Console.ResetColor();
//Console.Beep();

string input = Console.ReadLine();
int score = Convert.ToInt32(input);
if (score >= 90)
{
    Console.WriteLine("A");
}
else if (score >= 80)
{
    Console.WriteLine("B");
}
else if (score >= 70)
{
    Console.WriteLine("C");
}
else if (score >= 60)
{
    Console.WriteLine("D");
}
else
{
    Console.WriteLine("F");
}

