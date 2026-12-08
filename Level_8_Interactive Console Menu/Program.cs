Console.Title = "Adventure Game";
Console.ForegroundColor = ConsoleColor.Yellow;


Console.WriteLine($"\n\n{"================================",34}\n");
Console.WriteLine($"{"WELCOME TO ADVENTURE GAME", 27}");
Console.WriteLine($"\n{"================================",34}");

Console.ResetColor();
Console.WriteLine("\n\n\n\n\n\nPress any key to continue...");
Console.ReadKey(true);
Console.Clear();

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine($"\n\n{"MAIN MENU",11}");
Console.WriteLine($"{"================================",34}\n");

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("[1] Start Game");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("[2] Settings");

Console.ForegroundColor = ConsoleColor.Blue;
Console.WriteLine("[3] About");

Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("[4] Exit");

Console.ResetColor();
Console.WriteLine("\n\n\n\n\n\nPress any key to close...");
Console.Beep();
Console.ReadKey(true);


