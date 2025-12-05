using System.Security.Cryptography;
using System.Text;

namespace TenderApp.Utils
{
    public static class HashHelper
    {
        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);

            return BitConverter.ToString(hash).Replace("-", "");
        }
    }
}
