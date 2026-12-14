const int ropePrice = 10;
const int torchesPrice = 15;
const int climbingEquipmentPrice = 25;
const int cleanWaterPrice = 1;
const int machetePrice = 20;
const int canoePrice = 200;
const int foodSuppliesPrice = 1;
const string discountEligibleName = "Elvin";

Console.WriteLine("Welcome to the Adventure Store!");
Console.WriteLine("The following items are available: ");
Console.WriteLine("1 - Rope");
Console.WriteLine("2 - Torches");
Console.WriteLine("3 - Climbing Equipment");
Console.WriteLine("4 - Clean Water");
Console.WriteLine("5 - Machete");
Console.WriteLine("6 - Canoe");
Console.WriteLine("7 - Food Supplies");

Console.Write("What number do you want to see the price of?: ");
int number = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter your name to check if you qualify for a 50% discount: ");
string? userName = Console.ReadLine();

bool isEligibleForDiscount = userName == discountEligibleName;

(string productName, int basePrice) = number switch
{
	1 => ("Rope", ropePrice),
	2 => ("Torches", torchesPrice),
	3 => ("Climbing Equipment", climbingEquipmentPrice),
	4 => ("Clean Water", cleanWaterPrice),
	5 => ("Machete", machetePrice),
	6 => ("Canoe", canoePrice),
	7 => ("Food Supplies", foodSuppliesPrice),
	_ => ("", -1)
};
if(basePrice == -1)
{
	Console.WriteLine("Invalid selection. Please choose a number between 1 and 7.");
}else {
 double finalPrice = isEligibleForDiscount ? basePrice / 2.0 : basePrice;
 Console.WriteLine($"{productName} costs {finalPrice:F2} gold.");
}



