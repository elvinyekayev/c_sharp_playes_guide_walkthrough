FoodType GetFoodType()
{
    FoodType type;
    bool isValid;
    Console.Write("Food type (Soup, Stew, Gumbo):");

    do
    {
        string? input = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;
        isValid = Enum.TryParse(input, ignoreCase: true, out type) && !int.TryParse(input, out _) &&
                  Enum.IsDefined(type);
        if (!isValid)
            Console.Write("Invalid choice. Try again: ");
    } while (!isValid);

    return type;
}

MainIngredient GetIngredient()
{
    MainIngredient ingredient;
    bool isValid;
    Console.Write("Ingredient (Mushrooms, Chicken, Carrots, Potatoes):");

    do
    {
        string? input = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;
        isValid = Enum.TryParse(input, ignoreCase: true, out ingredient) && !int.TryParse(input, out _) &&
                  Enum.IsDefined(ingredient);
        if (!isValid)
            Console.Write("Invalid choice. Try again: ");
    } while (!isValid);

    return ingredient;
}

Seasoning GetSeasoning()
{
    Seasoning seasoning;
    bool isValid;
    Console.Write("Seasoning (Spicy, Salty, Sweet):");
    do
    {
        string? input = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;
        isValid = Enum.TryParse(input, ignoreCase: true, out seasoning) && !int.TryParse(input, out _) &&
                  Enum.IsDefined(seasoning);
        if (!isValid)
            Console.Write("Invalid choice. Try again: ");
    } while (!isValid);

    return seasoning;
}

(FoodType Type, MainIngredient Ingredient, Seasoning Seasoning) soup = (GetFoodType(), GetIngredient(), GetSeasoning());

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"\n{soup.Seasoning} {soup.Ingredient} {soup.Type}");
Console.ResetColor();


Console.WriteLine("\n\n Please enter any key");
Console.ReadKey(true);


enum FoodType
{
    Soup,
    Stew,
    Gumbo
}

enum MainIngredient
{
    Mushrooms,
    Chicken,
    Carrots,
    Potatoes
}

enum Seasoning
{
    Spicy,
    Salty,
    Sweet
}