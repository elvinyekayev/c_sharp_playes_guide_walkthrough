namespace ThePasswordValidator
{
    internal class PasswordValidator
    {
        public bool IsValid(string password)
        {
            if (password.Length < 6 || password.Length > 13)
                return false;
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            foreach (char letter in password)
            {
                if (letter == 'T' || letter == '&')
                    return false;
                if (char.IsUpper(letter))
                    hasUpper = true;
                else if (char.IsLower(letter))
                    hasLower = true;
                else if (char.IsDigit(letter))
                    hasDigit = true;
            }

            return hasUpper && hasLower && hasDigit;
        }
    }
}
