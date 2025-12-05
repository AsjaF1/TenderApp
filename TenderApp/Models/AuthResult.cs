using TenderApp.Models;

namespace TenderApp.Services
{
    public class AuthResult
    {
        public bool Success { get; init; }
        public string? Message { get; init; }
        public User? User { get; init; }

        public static AuthResult Ok(string? message = "OK", User? user = null) =>
            new() { Success = true, Message = message, User = user };

        public static AuthResult Fail(string message) =>
            new() { Success = false, Message = message };
    }
}
