//Console.WriteLine("Hello, there!");
//Console.WriteLine("My name is Dug.");
//Console.WriteLine("I have just met you and I love you.");
//Console.WriteLine("Səncə, bir proqram neçə statement-dən ibarət ola bilər?");
//Console.WriteLine("İstəlinən qədər.");

//string name;
//name = "User";
//Console.WriteLine($"Hello, {name}!");

//string name;
//Console.Write("Please enter your name: ");
//name = Console.ReadLine();
//Console.WriteLine("Hi " + name);

//Console.WriteLine("Bread is ready.");
//Console.WriteLine("Who is the bread for?");
//string name = Console.ReadLine() ?? "";
//Console.WriteLine("Noted:" + name + " got bread.");

//SayHello();

//static void SayHello()
//{
//	Console.WriteLine("Hello, there!");
//}

Console.WriteLine("What is your favorite Number?");
string favoriteNMUmberText = Console.ReadLine() ?? "";
int favoriteNumber = Convert.ToInt32(favoriteNMUmberText);

Console.WriteLine($"Your favorite number is {favoriteNumber}.");
