Console.Write("Enter x coordinate: ");
int xCoordinate = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter y coordinate: ");
int yCoordinate = Convert.ToInt32(Console.ReadLine());

if(xCoordinate > 0 && yCoordinate > 0)
{
	Console.WriteLine("The enemy is to the northeast!");
}
else if (xCoordinate < 0 && yCoordinate > 0)
{
	Console.WriteLine("The enemy is to the northwest!");
}
else if (xCoordinate < 0 && yCoordinate < 0)
{
	Console.WriteLine("The enemy is to the southwest!");
}
else if (xCoordinate > 0 && yCoordinate < 0)
{
	Console.WriteLine("The enemy is to the southeast!");
}
else if (xCoordinate == 0 && yCoordinate > 0)
{
	Console.WriteLine("The enemy is to the north!");
}
else if (xCoordinate == 0 && yCoordinate < 0)
{
	Console.WriteLine("The enemy is to the south!");
}
else if (xCoordinate > 0 && yCoordinate == 0)
{
	Console.WriteLine("The enemy is to the east!");
}
else if (xCoordinate < 0 && yCoordinate == 0)
{
	Console.WriteLine("The enemy is to the west!");
}
else
{
	Console.WriteLine("The enemy is here!");
}
