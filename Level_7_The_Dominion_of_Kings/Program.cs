//const int pointPerProvince = 6;
//const int pointPerDuchy = 3;
//const int pointPerEstate = 1;

//Console.Write("Enter the number of provinces Melik:");
//int provincesMelik = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter the number of duchies Melik:");
//int duchiesMelik = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter the number of estates Melik:");
//int estatesMelik = Convert.ToInt32(Console.ReadLine());

//int totalScoreMelik = 0;
//totalScoreMelik += (provincesMelik * pointPerProvince);
//totalScoreMelik += (duchiesMelik * pointPerDuchy);
//totalScoreMelik += (estatesMelik * pointPerEstate);

//Console.Write("Enter the number of provinces Casik:");
//int provincesCasik = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter the number of duchies Casik:");
//int duchiesCasik = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter the number of estates Casik:");
//int estatesCasik = Convert.ToInt32(Console.ReadLine());

//int totalScoreCasik = 0;
//totalScoreCasik += (provincesCasik * pointPerProvince);
//totalScoreCasik += (duchiesCasik * pointPerDuchy);
//totalScoreCasik += (estatesCasik * pointPerEstate);

//Console.Write("Enter the number of provinces Balik:");
//int provincesBalik = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter the number of duchies Balik:");
//int duchiesBalik = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter the number of estates Balik:");
//int estatesBalik = Convert.ToInt32(Console.ReadLine());

//int totalScoreBalik = 0;
//totalScoreBalik += (provincesBalik * pointPerProvince);
//totalScoreBalik += (duchiesBalik * pointPerDuchy);
//totalScoreBalik += (estatesBalik * pointPerEstate);

//Console.WriteLine($"Total kingdom score Melik: {totalScoreMelik}");
//Console.WriteLine($"Total kingdom score Casik: {totalScoreCasik}");
//Console.WriteLine($"Total kingdom score Balik: {totalScoreBalik}");

//int a = 17;
//int b = 5;
//int c = 3;
//int d = 2;


//var result1 = a + b * c; // 17 + (5 * 3) = 17 + 15 = 32
//var result2 = (a + b) * c; // (17 + 5) * 3 = 22 * 3 = 66
//var result3 = a / b * c; // (17 / 5) * 3 = 3 * 3 = 9
//var result4 = a / (b * c); // 17 / (5 * 3) = 17 / 15 = 1 
//var result5 = a % b + c * d; // (17 % 5) + (3 * 2) = 2 + 6 = 8
//var result6 = -a + b * c; // (-17) + (5 * 3) = -17 + 15 = -2
//var result7 = a - b - c; // 17 - 5 - 3 = 9
//var result8 = a - (b - c); // 17 - (5 - 3) = 17 - 2 = 15
//var result9 = (double)a / b + c; // (double)17 / 5 + 3 = 3.4 + 3 = 6.4
//var result10 = (double)(a / b) + c; // (double)(17 / 5) + 3 = 3 + 3 = 6.0

//int x = 5;
//int y = 10;

//int result1 = x++;  // result1 = 5, x = 6,  y = 10
//Console.WriteLine($"result1: {result1}, x: {x}, y: {y}");
//int result2 = ++x;  // result2 = 7, x = 7, y = 10
//Console.WriteLine($"result2: {result2}, x: {x}, y: {y}");
//int result3 = y--; // result3 = 10, x = 7, y = 9
//Console.WriteLine($"result3: {result3}, x: {x}, y: {y}");
//int result4 = --y; // result4 = 8, x = 7,  y = 8
//Console.WriteLine($"result4: {result4}, x: {x}, y: {y}");
//int result5 = x++ + ++y; // result5 = 7 + 9 = 16, x = 8, y = 9
//Console.WriteLine($"result5: {result5}, x: {x}, y: {y}");
//int result6 = --x + y--; // result6 = 7 + 9 = 16, x = 7, y = 8
//Console.WriteLine($"result6: {result6}, x: {x}, y: {y}");
//int result7 = x++ * --y; // result7 = 7 * 7 = 49, x = 8, y = 7
//Console.WriteLine($"result7: {result7}, x: {x}, y: {y}");
//int result8 = ++x + x++; // result8 = 9 + 9 = 18, x = 10, y = 7
//Console.WriteLine($"result8: {result8}, x: {x}, y: {y}");
//int result9 = y-- + --y; // result9 = 7 + 6 = 13, y = 5, x = 10
//Console.WriteLine($"result9: {result9}, x: {x}, y: {y}");
//int result10 = x + y; // result10 = 10 + 5 = 15, x = 10, y = 5
//Console.WriteLine($"result10: {result10}, x: {x}, y: {y}");

Console.Write("Enter the radius of the circle:");
double radius = Convert.ToDouble(Console.ReadLine());
double diameter = 2 * radius;
double circumference = 2 * Math.PI * radius;
double area = Math.PI * Math.Pow(radius, 2);
double calculatedRadius =Math.Sqrt(area / Math.PI);

Console.WriteLine($"Diameter: {Math.Round(diameter, 2)}");
Console.WriteLine($"Circumference: {Math.Round(circumference, 2)}");
Console.WriteLine($"Area: {Math.Round(area,2)}");
Console.WriteLine($"Calculated radius: {Math.Round(calculatedRadius, 2)}");







