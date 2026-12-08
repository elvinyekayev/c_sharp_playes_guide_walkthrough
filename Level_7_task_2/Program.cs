//Console.Write("Enter your full name: ");
//string userFullName = Console.ReadLine() ?? "";
//Console.Write("Enter your age: ");
//int userAge = Convert.ToInt32(Console.ReadLine());
//Console.Write("Enter your height: ");
//double userHeight = Convert.ToDouble(Console.ReadLine());
//Console.Write("Enter your monthly salary: ");
//decimal monthlySalary = Convert.ToDecimal(Console.ReadLine());
//Console.Write("Enter your first initial: ");
//char firstInitial = Convert.ToChar(Console.ReadLine() ?? "");
//Console.Write("Are you employed (true/false):");
//bool isEmployed = Convert.ToBoolean(Console.ReadLine());


//Console.WriteLine($"Full Name: {userFullName}");
//Console.WriteLine($"Age: {userAge}");
//Console.WriteLine($"Height: {userHeight} m");
//Console.WriteLine($"Monthly Salary: {monthlySalary} AZN");
//Console.WriteLine($"First Initial: {firstInitial}");
//Console.WriteLine($"Is Employed: {isEmployed}");



//var firstNumber = 255; //int
//var secondNumber = 4_000_000_000; //int
//var thirdNumber = 5_000_000_000; //long
//var fourthNumber = 255U; //uint
//var fifthNumber = 255L; // long
//var sixthNumber = 255UL; //ulong
//var seventhNumber = 15.5; // double
//var eighthNumber = 15.5F; //float
//var ninthNumber = 15.5M; //decimal
//var character = 'A';  //char
//var message = "A"; //string
//var isActive = true; //bool

//int firstDecimalNumber = 25;
//int firstBinaryNumber = 0b11001;
//int firstHexNumber = 0x19;
//int secondDecimalNumber = 100;
//int secondBinaryNumber = 0b1100100;
//int secondHexNumber = 0x64;
//int thirdDecimalNumber = 175;
//int thirdBinaryNumber = 0b10101111;
//int thirdHexNumber = 0xAF;
//int fourthDecimalNumber = 240;
//int fourthBinaryNumber = 0b11110000;
//int fourthHexNumber = 0xF0;

//Console.WriteLine($"Decimal: {firstDecimalNumber} | Binary value: 0b{firstBinaryNumber} | Hexadecimal value: {firstHexNumber}");
//Console.WriteLine($"Decimal: {secondDecimalNumber} | Binary value: {secondBinaryNumber} | Hexadecimal value: {secondHexNumber}");
//Console.WriteLine($"Decimal: {thirdDecimalNumber} | Binary value: {thirdBinaryNumber} | Hexadecimal value: {thirdHexNumber}");
//Console.WriteLine($"Decimal: {fourthDecimalNumber} | Binary value: {fourthBinaryNumber} | Hexadecimal value: {fourthHexNumber}");

//string ageText = "28";
//string priceText = "1499.95";
//string temperatureText = "-12.75";
//string statusText = "true";

//int age = Convert.ToInt32(ageText); 
//decimal price = Convert.ToDecimal(priceText);
//double temperature = Convert.ToDouble(temperatureText);
//bool status = Convert.ToBoolean(statusText);

//double firstNumber = 0.1;
//double secondNumber = 0.2;
//double sumDoubles = firstNumber + secondNumber; // 0.30000001192092896 binary ile hesabladığı üçün
//Console.WriteLine(sumDoubles);
//decimal firstDecimal = 0.1M;
//decimal secondDecimal = 0.2M;
//decimal sumDecimal = firstDecimal + secondDecimal; // 0.3
//Console.WriteLine(sumDecimal);
//double positiveNumber = 12.75;
//int positiveNumberInt = Convert.ToInt32(positiveNumber); // 13 yuxarıya yuvarlaq olacaq
//Console.WriteLine(positiveNumberInt);
//double negativeNumber = -12.75;
//int negativeNumberInt = Convert.ToInt32(negativeNumber); // -13 yuxarıya yuvarlaq olacaq
//Console.WriteLine(negativeNumberInt);


int a = 10;
int b = 20;
int c = 30;
Console.WriteLine($"a: {a}, b: {b}, c: {c}");

int temp = a  + b + c; // 60
a = temp - a - b; // 60 - 10 -20 = 30
b = temp - b - c; // 60 - 20 - 30 = 10
c = temp - b - c; // 60 - 10 -30 = 20
Console.WriteLine($"a: {a}, b: {b}, c: {c}");

