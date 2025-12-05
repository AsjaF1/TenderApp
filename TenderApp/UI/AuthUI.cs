using TenderApp.Services;
using TenderApp.Models;

namespace TenderApp.UI
{
    public static class AuthUI
    {
        public static User? LoggedInUser = null;

        // =====================================================
        //                    REGISTRACIJA
        // =====================================================
            public static AuthResult Register(AuthService auth)
        {
            Console.Clear();
            Console.WriteLine("===== REGISTRACIJA =====");

            string username;
            string password;
            string role;

            // --- USERNAME LOOP ---
            while (true)
            {
                Console.Write("Korisničko ime: ");
                username = Console.ReadLine()!;

                var uCheck = auth.CheckUsername(username);
                if (uCheck.Success) break;

                Console.WriteLine(uCheck.Message);
            }

            // --- PASSWORD LOOP ---
            while (true)
            {
                Console.Write("Lozinka: ");
                password = Console.ReadLine()!;

                var pCheck = auth.CheckPasswordStrength(password, username);
                if (pCheck.Success) break;

                Console.WriteLine(pCheck.Message);
            }

            // --- ROLE LOOP ---
            while (true)
            {
                Console.Write("Uloga (admin/supplier/guest): ");
                role = Console.ReadLine()!;

                var rCheck = auth.CheckRole(role);
                if (rCheck.Success) break;

                Console.WriteLine(rCheck.Message);
            }

            // --- FINALLY: CALL REGISTER ---
            var result = auth.Register(username, password, role);
            Console.WriteLine(result.Message);

            if (result.Success)
            {
                LoggedInUser = result.User;
                Console.WriteLine($"Korisnik kreiran: {result.User!.Username} ({result.User.Role})");
            }

            Console.WriteLine("\nPritisni ENTER za nastavak...");
            Console.ReadKey();

            return result;
        }


        // =====================================================
        //                       LOGIN
        // =====================================================
        public static void Login(AuthService auth)
        {
            Console.Clear();
            Console.WriteLine("===== PRIJAVA =====");

            string username;

            // --- USERNAME LOOP ---
            while (true)
            {
                Console.Write("Korisničko ime: ");
                username = Console.ReadLine()!;

                var check = auth.CheckUserExists(username);
                if (check.Success)
                {
                    LoggedInUser = check.User;
                    break;
                }

                Console.WriteLine(check.Message);
            }

            // --- PASSWORD LOOP ---
            while (true)
            {
                Console.Write("Lozinka: ");
                string password = Console.ReadLine()!;

                var result = auth.Login(username, password);

                Console.WriteLine(result.Message);

                if (result.Success)
                {
                    LoggedInUser = result.User!;
                    Console.WriteLine($"Ulogovani ste kao: {result.User!.Username} ({result.User.Role})");
                    break;
                }

                // account locked → stop
                if (LoggedInUser != null && LoggedInUser.IsLocked)
                {
                    Console.ReadKey();
                    return;
                }

                // wrong password → loop continues automatically
            }

            Console.WriteLine("\nPritisni ENTER za nastavak...");
            Console.ReadKey();
        }
    }
}
