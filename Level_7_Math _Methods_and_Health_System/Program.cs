
const int maxHealth = 100;
const int minHealth = 0;
int initHealth = 80;
int health = initHealth;
const int maxHealing = 30;
const int minHealing = 0;

Console.WriteLine($"Initial health: {health}/{maxHealth}");

Console.Write("Enter enemy damage: ");
int damage = Math.Abs(Convert.ToInt32(Console.ReadLine()));
health -= damage;
health = Math.Clamp(health, minHealth, maxHealth);
vis
Console.WriteLine($"Health after damage: {health}/{maxHealth}");

Console.Write("Enter healing amount:");
int healing = Convert.ToInt32(Console.ReadLine());
healing = Math.Min(maxHealing, Math.Max(minHealing, healing));

Console.WriteLine($"Allowed healing: {healing   }");
health += healing;
health = Math.Clamp(health, minHealth, maxHealth);

Console.WriteLine($"Final health: {health}/{maxHealth}");
int missingHealth = maxHealth - health;

Console.WriteLine($"Missing health: {missingHealth}");