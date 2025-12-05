using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Services;
using TenderApp.Data;
using TenderApp.Models;
using TenderApp.Utils;

namespace TenderApp.Tests.Auth
{
    [TestClass]
    public class AuthService_IncrementFailedAttempts_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();
            Database.Users.Clear();
        }

        [TestMethod]
        [DoNotParallelize]
        public void IncrementFailedAttempts_ShouldIncreaseFailedAttempts_WhenPasswordIncorrect()
        {
            // Arrange
            var user = new User
            {
                Username = "asjaF",
                PasswordHash = HashHelper.HashPassword("CorrectPassword1!"),
                Role = "admin",
                FailedAttempts = 0
            };
            Database.Users.Add(user);

            // Act — Login indirektno poziva IncrementFailedAttempts
            var result = _service.Login("asjaF", "WrongPassword!");

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual(1, user.FailedAttempts);
        }
    }
}
