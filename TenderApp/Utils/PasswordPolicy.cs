namespace TenderApp.Services
{
    public static class PasswordPolicy
    {
        private static readonly string specialChars = "!@#$%^&*()-_=+[]{};:'\",.<>/?";

        private static readonly HashSet<string> WeakPasswords = new()
        {
            "123456", "password", "qwerty", "abc123", "admin", "111111",
            "123123", "pass", "lozinka", "test123", "000000"
        };

        public static (bool IsStrong, string? ErrorMessage) Validate(string password, string username)
        {
            // 1. minimalna dužina
            if (password.Length < 10)
                return (false, "Lozinka mora imati najmanje 10 karaktera.");

            // 2. veliko slovo
            if (!password.Any(char.IsUpper))
                return (false, "Lozinka mora sadržavati najmanje jedno veliko slovo.");

            // 3. malo slovo
            if (!password.Any(char.IsLower))
                return (false, "Lozinka mora sadržavati najmanje jedno malo slovo.");

            // 4. broj
            if (!password.Any(char.IsDigit))
                return (false, "Lozinka mora sadržavati najmanje jedan broj.");

            // 5. specijalni znak
            if (!password.Any(c => specialChars.Contains(c)))
                return (false, "Lozinka mora sadržavati barem jedan specijalni znak (!@#$%^&* itd.).");

            // 6. zabranjene “slabe” lozinke
            if (WeakPasswords.Contains(password.ToLower()))
                return (false, "Lozinka je previše jednostavna i lako pamtljiva.");

            // 7. slična korisničkom imenu
            if (password.ToLower().Contains(username.ToLower()))
                return (false, "Lozinka ne smije sadržavati korisničko ime.");

            // 8. previše ponavljanja karaktera
            if (ContainsRepeatingChars(password))
                return (false, "Lozinka ne smije imati više od 3 ista karaktera zaredom.");

            return (true, null);
        }

        private static bool ContainsRepeatingChars(string input)
        {
            int count = 1;
            for (int i = 1; i < input.Length; i++)
            {
                if (input[i] == input[i - 1])
                {
                    count++;
                    if (count > 3) return true;
                }
                else count = 1;
            }
            return false;
        }
    }
}
