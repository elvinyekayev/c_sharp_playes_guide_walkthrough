namespace TheOldRobot
{
    internal class EastCommand : RobotCommand
    {
        public override void Run(Robot robot)
        {
            if (robot.IsPowered)
                robot.X++;
        }
    }
}
