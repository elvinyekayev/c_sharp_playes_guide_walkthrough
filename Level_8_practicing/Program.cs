Console.Title = "Defense of Consolas";

Console.Write("Enter the Target Row:");
int targetRow = Convert.ToInt32(Console.ReadLine()); 
Console.Write("Enter the Target Column: ");
int targetColumn = Convert.ToInt32(Console.ReadLine()); 

Console.ForegroundColor = ConsoleColor.Green;

Console.WriteLine("Deploy to:");
Console.WriteLine($"({targetRow}, {targetColumn - 1})");
Console.WriteLine($"({targetRow - 1}, {targetColumn})");
Console.WriteLine($"({targetRow}, {targetColumn + 1})");
Console.WriteLine($"({targetRow + 1}, {targetColumn})");

Console.ResetColor();
Console.Beep();