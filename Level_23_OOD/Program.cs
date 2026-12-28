//AsteroidsGame game = new AsteroidsGame();
//game.Run();

//public class AsteroidsGame
//{
//    private Asteroid[] _asteroids;

//    public AsteroidsGame()
//    {
//        _asteroids = new Asteroid[5];

//        _asteroids[0] = new Asteroid(100, 200, -4, -2);
//        _asteroids[1] = new Asteroid(-50, 100, 1, +3);
//        _asteroids[2] = new Asteroid(0, 0, 2, 1);
//        _asteroids[3] = new Asteroid(400, -100, -3, -1);
//        _asteroids[4] = new Asteroid(200, -300, 0, 3);
//    }

//    public void Run()
//    {
//        while (true)
//        {
//            foreach (Asteroid asteroid in _asteroids)
//                asteroid.Update();
//        }
//    }
//}

//public class Asteroid
//{
//    public float PositionX { get; private set; }
//    public float PositionY { get; private set; }
//    public float VelocityX { get; private set; }
//    public float VelocityY { get; private set; }

//    public Asteroid(
//    float positonX, float positionY,
//    float velocityX, float velocityY)
//    {
//        PositionX = positonX;
//        PositionY = positionY;
//        VelocityX = velocityX;
//        VelocityY = velocityY;
//    }

//    public void Update()
//    {
//        PositionY += VelocityX;
//        PositionY += VelocityY;
//    }
//}


//Product product =  new Product(100);

//Order order = new Order(product);
//product.Price = 150;

//Console.WriteLine(order.GetTotal());

//class Product
//{
//    public decimal Price { get; set; }

//    public Product(decimal price)
//    {
//        Price = price;
//    }
//}

//class Order
//{
//    private Product _product;

//    public Order(Product product)
//    {
//        _product = product;
//    }

//    public decimal GetTotal()
//    {
//        return _product.Price;
//    }
//}


//Product first = new Product(100);
//Product second = new Product(200);

//DiscountSystem system = new DiscountSystem();

//system.ApplyDiscount(first);
//system.ApplyDiscount(second);
//system.ApplyDiscount(first);

//Console.WriteLine($"{first.Price}, {second.Price}");

//class Product
//{
//    public decimal Price { get; set; }

//    public Product(decimal price)
//    {
//        Price = price;
//    }
//}

//class DiscountSystem
//{
//    public void ApplyDiscount(Product product)
//    {
//        product.Price -= 20;
//    }
//}

//Game first = new Game(100);
//Game second = new Game(200);

//Game.Current = first;

//ScoreSystem scoreSystem = new ScoreSystem();

//scoreSystem.AddPoints(50);

//Game.Current = second;

//scoreSystem.AddPoints(30);

//Console.WriteLine($"{first.Score}, {second.Score}");

//class Game
//{
//    public static Game? Current { get; set; }
//    public int Score { get; set; }

//    public Game(int score)
//    {
//        Score = score;
//    }
//}

//class ScoreSystem
//{
//    public void AddPoints(int points)
//    {
//        if (Game.Current != null)
//        {
//            Game.Current.Score += points;
//        }
//    }
//}

Player first = new Player(100);
Player second = new Player(200);

DamageSystem system = new DamageSystem();

system.Target = first;
system.AppyDamage(20);

system.Target = second;
system.AppyDamage(50);

system.Target = null;
system.AppyDamage(30);

Console.WriteLine($"{first.Health}, {second.Health}");

class Player
{
    public int Health { get; set; }

    public Player(int health)
    {
        Health = health;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
    }
}

class DamageSystem
{
    public Player? Target { get; set; }

    public void AppyDamage(int damage)
    {
        Target?.TakeDamage(damage);
    }
}