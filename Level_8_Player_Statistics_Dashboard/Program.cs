Console.Title = "Player Statistics Dashboard";

Console.WriteLine("Enter the player name");
string playerName = Console.ReadLine() ?? "";

Console.WriteLine("Enter the player level");
string playerLevel = Console.ReadLine() ?? "";

Console.WriteLine("Enter the Current Health");
int currentHealth = Convert.ToInt32(Console.ReadLine() ?? "");

Console.WriteLine("Enter the Maximum Health");
int maximumHealth = Convert.ToInt32(Console.ReadLine() ?? "");

Console.WriteLine("Enter the Current Experience");
int currentExperience = Convert.ToInt32(Console.ReadLine() ?? "");

Console.WriteLine("Enter the Required Experience");
int requiredExperience = Convert.ToInt32(Console.ReadLine() ?? "");

Console.WriteLine("Enter the Gold count");
decimal gold = Convert.ToDecimal( Console.ReadLine() ?? "");

Console.WriteLine("Enter the Total Battles");
int totalBatles = Convert.ToInt32(Console.ReadLine() ?? "");

Console.WriteLine("Enter the Won Battles");
int wonBatles = Convert.ToInt32(Console.ReadLine() ?? "");

decimal healthPercentage = (decimal)currentHealth / maximumHealth * 100;
decimal experiencePercentage = (decimal)currentExperience / requiredExperience * 100;
int remainingExperience = requiredExperience - currentExperience;
int lostBattles = totalBatles - wonBatles;
decimal winRate = (decimal)wonBatles / totalBatles * 100;

