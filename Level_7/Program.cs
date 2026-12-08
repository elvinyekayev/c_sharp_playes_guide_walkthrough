
int productId = 1001;
string productName = "Samsung Galaxy S26";
decimal productPrice = 1899.99M;
int stockQuantity = 150;
double productWeight = 0.185;
char categoryCode = 'E';
bool isAvailable = true;
long totalSales = 5_000_000_000;
double warehouseTemperature = -12.75;
decimal productDiscount = 15.5M;

Console.WriteLine($"Product ID: {productId}");
Console.WriteLine($"Product Name: {productName}");
Console.WriteLine($"Price: {productPrice} AZN");
Console.WriteLine($"Stock Quantity: {stockQuantity}");
Console.WriteLine($"Weight: {productWeight} kg");
Console.WriteLine($"Category Code: {categoryCode}");
Console.WriteLine($"Is Avialable: {isAvailable}");
Console.WriteLine($"Total Sales: {totalSales}");
Console.WriteLine($"Warehouse Temperature: {warehouseTemperature} °C");
Console.WriteLine($"Discount: {productDiscount}%");