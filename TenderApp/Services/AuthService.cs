using TenderApp.Data;
using TenderApp.Models;
using TenderApp.Utils;

namespace TenderApp.Services
{
    public class AuthService
    {
        private const int MaxFailedAttempts = 3;
        private readonly TimeSpan LockDuration = TimeSpan.FromMinutes(5);
        private readonly IPasswordPolicy _policy;

        //-------------------------------------------------------------------------------------------------------------------------------------//
        public AuthResult CheckUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return AuthResult.Fail("Korisničko ime ne može biti prazno.");

            if (username.Length < 3)
                return AuthResult.Fail("Korisničko ime mora imati najmanje 3 karaktera.");

            if (Database.Users.Any(u => u.Username == username.ToLower()))
                return AuthResult.Fail("Korisničko ime već postoji.");

            return AuthResult.Ok();
        }

        //-------------------------------------------------------------------------------------------------------------------------------------//
        public AuthResult CheckPasswordStrength(string password, string username)
        {
            var result = PasswordPolicy.Validate(password, username);

            if (!result.IsStrong)
                return AuthResult.Fail(result.ErrorMessage!);

            return AuthResult.Ok();
        }

        //-------------------------------------------------------------------------------------------------------------------------------------//
        public AuthResult CheckRole(string role)
        {
            string r = role.ToLower();

            if (r != "admin" && r != "supplier" && r != "guest")
                return AuthResult.Fail("Uloga nije validna.");

            return AuthResult.Ok();
        }

        //-------------------------------------------------------------------------------------------------------------------------------------//
        public AuthResult CheckUserExists(string username)
        {
            var user = Database.Users
                .FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (user == null)
                return AuthResult.Fail("Korisničko ime ne postoji.");

            return AuthResult.Ok(user: user);
        }

        //-------------------------------------------------------------------------------------------------------------------------------------//
        private AuthResult CheckLockStatus(User user)
        {
            if (user.IsLocked && user.LockUntil != null)
            {
                if (DateTime.Now <= user.LockUntil)
                {
                    return AuthResult.Fail(
                        $"Nalog je zaključan do {user.LockUntil.Value:T}."
                    );
                }

                // lock je istekao → reset
                ResetLock(user);
            }

            return AuthResult.Ok();
        }

        //-------------------------------------------------------------------------------------------------------------------------------------//
        protected virtual AuthResult VerifyPassword(User user, string password)
        {
            var computed = HashHelper.HashPassword(password);

            if (user.PasswordHash.Equals(computed, StringComparison.OrdinalIgnoreCase))
                return AuthResult.Ok();

            // pogrešna lozinka
            IncrementFailedAttempts(user);

            if (user.FailedAttempts >= MaxFailedAttempts)
            {
                LockUser(user);
                return AuthResult.Fail(
                    $"Previše pogrešnih pokušaja. Nalog je zaključan na {LockDuration.TotalMinutes} minuta."
                );
            }

            int remaining = MaxFailedAttempts - user.FailedAttempts;

            return AuthResult.Fail(
                $"Pogrešna lozinka. Preostalo pokušaja: {remaining}"
            );
        }

        //-------------------------------------------------------------------------------------------------------------------------------------//
        private void ResetLock(User user)
        {
            user.FailedAttempts = 0;
            user.IsLocked = false;
            user.LockUntil = null;
        }

        //-------------------------------------------------------------------------------------------------------------------------------------//
        private void IncrementFailedAttempts(User user)
        {
            user.FailedAttempts++;
        }

        //-------------------------------------------------------------------------------------------------------------------------------------//
        private void LockUser(User user)
        {
            user.IsLocked = true;
            user.LockUntil = DateTime.Now.Add(LockDuration);
        }

        //-------------------------------------------------------------------------------------------------------------------------------------//
        public AuthResult Login(string username, string password)
        {
            var userCheck = CheckUserExists(username);
            if (!userCheck.Success)
                return userCheck;

            var user = userCheck.User!;

            var lockCheck = CheckLockStatus(user);
            if (!lockCheck.Success)
                return lockCheck;

            var passCheck = VerifyPassword(user, password);
            if (!passCheck.Success)
                return passCheck;

            ResetLock(user);

            return AuthResult.Ok("Prijava uspješna!", user);
        }

        //-------------------------------------------------------------------------------------------------------------------------------------//
        public AuthResult Register(string username, string password, string role)
        {
            username = username.ToLower();

            // --- CHECK USERNAME ---
            var userCheck = CheckUsername(username);
            if (!userCheck.Success)
                return userCheck;

            // --- CHECK PASSWORD ---
            var passCheck = CheckPasswordStrength(password, username);
            if (!passCheck.Success)
                return passCheck;

            // --- CHECK ROLE ---
            var roleCheck = CheckRole(role);
            if (!roleCheck.Success)
                return roleCheck;

            // --- CREATE USER ---
            User user = new User
            {
                Username = username,
                PasswordHash = HashHelper.HashPassword(password),
                Role = role.ToLower(),
                FailedAttempts = 0,
                IsLocked = false,
                LockUntil = null
            };

            Database.Users.Add(user);

            return AuthResult.Ok("Registracija uspješna!", user);
        }

        public AuthService(IPasswordPolicy? policy = null)
        {
            _policy = policy ?? new PasswordPolicyAdapter();
        }
    }
}
