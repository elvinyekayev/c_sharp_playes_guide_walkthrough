Console.WriteLine("What kind of thing are we talking about?");
// Stores the name of the thing.
string? thingName = Console.ReadLine();
Console.WriteLine("How would you describe it? Big? Azure? Tattered?");
/* Stores description of the thing.*/
string? description = Console.ReadLine();
// Stores the suffix added to the name.
string nameSuffix = "Doom";
// Stores the model number.
string modelNumber = "3000";
//Console.WriteLine("The " + thingName + " " + description + " of " + nameSuffix + " " + modelNumber + "!");     
Console.WriteLine($"The {description} {thingName} of {nameSuffix} {modelNumber}");

/* I would use more meaningful variable names to make  the code easier to read and understand. */
decimal price = 1200;

decimal discount = price * 0.20m;
