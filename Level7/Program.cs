


sbyte verySmallNumber = -128;
byte smallNumber = 255;
short smallInteger = 32767;
ushort smallUnsignedInteger = 65535;
int integer = 2147483647;
uint unsignedInteger = 4294967295;
long largeInteger = 9223372036854775807;
ulong largeUnsignedInteger = 18446744073709551615;
float floatingPointNumber = 3.40282347E+38F;
double doublePrecisionNumber = 1.7976931348623157E+308;
decimal highPrecisionDecimal = 79228162514264337593543950335M;
char character = 'A';
bool booleanValue = true;
string text = "Hello, World!";

verySmallNumber = sbyte.MaxValue - 1;
smallNumber = byte.MaxValue - 1;
smallInteger = short.MaxValue - 1;
smallUnsignedInteger = ushort.MaxValue - 1;
integer = int.MaxValue - 1;
unsignedInteger = uint.MaxValue - 1;
largeInteger = long.MaxValue - 1;
largeUnsignedInteger = ulong.MaxValue - 1;
floatingPointNumber = 125.245F;
doublePrecisionNumber = 125.23232;
highPrecisionDecimal = decimal.MaxValue	- 1;
character = 'B';
booleanValue = false;
text = "Hi again!";

Console.WriteLine($"sbyte: {verySmallNumber}");
Console.WriteLine($"byte: {smallNumber}");
Console.WriteLine($"short: {smallInteger}");
Console.WriteLine($"ushort: {smallUnsignedInteger}");
Console.WriteLine($"int: {integer}");
Console.WriteLine($"uint: {unsignedInteger}");
Console.WriteLine($"long: {largeInteger}");
Console.WriteLine($"ulong: {largeUnsignedInteger}");
Console.WriteLine($"float: {floatingPointNumber}");
Console.WriteLine($"double: {doublePrecisionNumber}");
Console.WriteLine($"decimal: {highPrecisionDecimal}");
Console.WriteLine($"char: {character}");
Console.WriteLine($"bool: {booleanValue}");
Console.WriteLine($"string: {text}");