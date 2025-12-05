using TenderApp.Services;

namespace TenderApp.Utils
{
    public class PasswordPolicyAdapter : IPasswordPolicy
    {
        public bool IsPasswordStrong(string password, string username)
        {
            // poziva tvoju pravu PasswordPolicy.Validate
            var result = PasswordPolicy.Validate(password, username);

            return result.IsStrong;
        }
    }
}
