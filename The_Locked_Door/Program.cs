using The_Locked_Door;

int enteredPasscode = ValidPassCode("Enter initial passcode: ");

Door door = new Door(enteredPasscode);

while (true)
{
    Console.Write($"Door state: {door.State}. \nEnter command(open, close, lock, unlock, change passcode):");
    string? command = Console.ReadLine()?.Trim().ToLower();

    switch (command)
    {
        case "open":
            door.Open();
            break;
        case "close":
            door.Close();
            break;
        case "lock":
            if (door.Lock())
            ChangeTextColor("Door successfully locked", ConsoleColor.Green);
            break;
        case "unlock":
            int unlockPasscode = ValidPassCode("Enter passcode: ");
            door.Unlock(unlockPasscode);
            break;
        case "change passcode":
            int currentPasscode = ValidPassCode("Enter current passcode: ");
            int newPasscode = ValidPassCode("Enter new passcode: ");
            PasscodeChangeResult result = door.ChangePassCode(currentPasscode, newPasscode);
            switch (result)
            {
                case PasscodeChangeResult.Success:
                    ChangeTextColor("Passcode successfully changed.", ConsoleColor.Green);
                    break;
                case PasscodeChangeResult.IncorrectCurrentPasscode:
                    ChangeTextColor("Incorrect current passcode.", ConsoleColor.Red);
                    break;
                case PasscodeChangeResult.SameAsPasscode:
                    ChangeTextColor("new passcode same as current passcode", ConsoleColor.DarkYellow);
                    break;
            }
            break;
        default:
            ChangeTextColor("Invalid command", ConsoleColor.Red);
            break;
    }
}

int ValidPassCode(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int passcode))
        {
            return passcode;
        }
        ChangeTextColor("Invalid passcode. Please enter numbers only.", ConsoleColor.Red);
    }

}
void ChangeTextColor(string text, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.WriteLine(text);
    Console.ResetColor();
}

