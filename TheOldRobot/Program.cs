using TheOldRobot;

Robot robot = new Robot();

for (int i = 0; i < robot.Commands.Length; i++)
{
    Console.Write($"Command {i + 1} (on, off, north, south, west, east): ");
    string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

    RobotCommand? command = input switch
    {
        "on" => new OnCommand(),
        "off" => new OffCommand(),
        "north" => new NorthCommand(),
        "south" => new SouthCommand(),
        "west" => new WestCommand(),
        "east" => new EastCommand(),
        _ => null
    };

    if(command is null) {
        Console.WriteLine("Invalid command, try again.");
        i--;
        continue;
    }

    robot.Commands[i] = command;
}

robot.Run();
