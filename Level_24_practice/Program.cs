Truck truck = new Truck();

truck.TopSpeed = 100;
truck.CargoCapasity = 2;
truck.Drive();

Console.WriteLine(truck.ToString());

class Vehicle
{
    public int TopSpeed { get; set; }

    public void Drive()
    {
        Console.WriteLine("Diriving...");
    }
}

class Truck : Vehicle
{
    public int CargoCapasity { get; set; }
}

class Tank : Vehicle
{
    public void Fire()
    {
        Console.WriteLine("Firing..");
    }
}