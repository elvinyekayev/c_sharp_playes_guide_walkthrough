Console.Title = "Escape Sequence Laboratory";

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("===== ESCAPE SEQUENCE LABORATORY =====\n");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("[1] New Line");
Console.ResetColor();
Console.WriteLine("Name: Alex\nAge: 25\nCountry: Azerbaijan\n");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("[2] Horizontal Tab\n");
Console.ResetColor();
Console.WriteLine("Product\t\tQuantity\tPrice");
Console.WriteLine("Coffee\t\t5\t\t3.50");
Console.WriteLine("Tea\t\t10\t\t2.00");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\n[3] Double Quote");
Console.ResetColor();
Console.WriteLine("He said, \"Welcome to C#!\"\n");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("[4] File Path");
Console.ResetColor();
Console.WriteLine("C:\\Users\\Alex\\Documents\\Report.txt\n");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("[5] Carriage Return");

Console.ForegroundColor = ConsoleColor.Green;
Console.Write("Loading:0%");
Console.ReadKey(true);
Console.Write("\rLoading:25%");
Console.ReadKey(true);
Console.Write("\rLoading:50%");
Console.ReadKey(true);
Console.Write("\rLoading:75%");
Console.ReadKey(true);
Console.Write("\rLoading:100%");

Console.ResetColor();
Console.WriteLine("\n\n\nPress any key to exit...");
Console.ReadKey(true);
