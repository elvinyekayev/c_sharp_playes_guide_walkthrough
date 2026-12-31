using TheCard;

CardColor[] colors = Enum.GetValues<CardColor>();
CardRank[] ranks = Enum.GetValues<CardRank>();

foreach (CardColor color in colors)
{
    foreach (CardRank rank in ranks) {
        Card card = new Card(color, rank);
        string cardType = card.IsSymbol() ? "Symbol" : "Number";
        Console.ForegroundColor = card.Color switch
        {
            CardColor.Red => ConsoleColor.Red,
            CardColor.Blue => ConsoleColor.Blue,
            CardColor.Green => ConsoleColor.Green,
            CardColor.Yellow => ConsoleColor.Yellow,
            _ => ConsoleColor.White
        };
        Console.WriteLine($"The {card.Color} {card.Rank} {cardType}");
    }
}

Console.ResetColor();
Console.WriteLine("\n\nPress any key...");
Console.ReadKey(true);

/*
 * Niyə əvvəlki The Color tapşırığında rəngi təmsil etmək üçün class yaratdıq, amma bu tapşırıqda rəngi təmsil etmək üçün enum istifadə edirik?
 * 
 * cunki orada 0-255 qeder muxtelif reng ala bilme imkani vardi, burada ise konkret olara 4 reng var 
 * bunun ucun enum ddaha uygundur
 * 
 * */