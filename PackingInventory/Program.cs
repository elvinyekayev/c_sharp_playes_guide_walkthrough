using PackingInventory;

Pack pack = new Pack(10, 20, 30);

while (true)
{
    DisplayPackStatus();
    DisplayMenu();
    string? input = GetUserChoice();

    if (input == "0")
        break;

    InventoryItem? newItem = input switch
    {
        "1" => new Arrow(),
        "2" => new Bow(),
        "3" => new Rope(),
        "4" => new Water(),
        "5" => new FoodRations(),
        "6" => new Sword(),
        _ => null,
    };

    if (newItem == null)
    {
        Console.WriteLine("Invalid input");
        continue;
    }

    if (pack.Add(newItem))
        Console.WriteLine($"Added {newItem} to the pack.");
    else
        Console.WriteLine("Could not add this item to the pack.");

}

void DisplayPackStatus()
{
    Console.WriteLine(pack);
    Console.WriteLine($"Pack is currently at {pack.CurrentCount}/{pack.MaxCount} items, {pack.CurrentWeight}/{pack.MaxWeight} weight, and {pack.CurrentVolume}/{pack.MaxVolume} volume.");
}

void DisplayMenu()
{
    Console.WriteLine("""
    Item Inventory menu:
        1. Arrow
        2. Bow
        3. Rope
        4. Water
        5. Food
        6. Sword
        0. Exit
    """);
}

string GetUserChoice()
{
    return Console.ReadLine()?.Trim() ?? "";
}


