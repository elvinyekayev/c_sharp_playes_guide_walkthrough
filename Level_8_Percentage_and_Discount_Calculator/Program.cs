Console.Write("Enter original Price: ");
decimal originalPrice = Convert.ToDecimal(Console.ReadLine());
Console.Write("Enter discount percentage:");
decimal discountPercentage = Convert.ToDecimal(Console.ReadLine());

decimal discountAmount = originalPrice * discountPercentage / 100;
decimal finalPrice = originalPrice - discountAmount;
decimal payablePercentage = finalPrice / originalPrice;


Console.WriteLine($"Discount Amount: {discountAmount:F2} AZN");
Console.WriteLine($"Final Price: {finalPrice:F2} AZN");
Console.WriteLine($"Payable Percentage: {payablePercentage:P0}");