Console.WriteLine("Enter the base of the triangle:: ");
double baseLenght = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Enter the height of the triangle: ");
double height = Convert.ToDouble(Console.ReadLine());

double area = (baseLenght * height) / 2;
Console.WriteLine($"The area of the triangle is: {area}");
