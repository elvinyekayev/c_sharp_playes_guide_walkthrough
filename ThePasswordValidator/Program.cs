using ThePasswordValidator;

PasswordValidator validator = new PasswordValidator();

while (true)
{
    Console.WriteLine("Enter password");
    string password = Console.ReadLine() ?? string.Empty;

    if(password.Trim().ToLower() == "exit")
        break;

    if (validator.IsValid(password))
        ChangeTextColor("Valid password", ConsoleColor.Green);
    else
        ChangeTextColor("Invalid password", ConsoleColor.Red);
}

void ChangeTextColor(string text, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.WriteLine(text);
    Console.ResetColor();
}