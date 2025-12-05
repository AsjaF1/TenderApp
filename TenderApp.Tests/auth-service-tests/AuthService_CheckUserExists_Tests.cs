using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Services;
using TenderApp.Data;
using TenderApp.Models;

namespace TenderApp.Tests.Auth
{
    [TestClass]
    public class AuthService_CheckUserExists_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();
            Database.Users.Clear();
        }

        [TestMethod]
        public void CheckUserExists_ShouldFail_WhenUserDoesNotExist()
        {
            // act
            var result = _service.CheckUserExists("unknown");

            // assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Korisničko ime ne postoji.", result.Message);
        }

        [TestMethod]
        public void CheckUserExists_ShouldReturnUser_WhenUserExists()
        {
            // arrange
            Database.Users.Add(new User
            {
                Username = "asjaF",
                PasswordHash = "hash123",
                Role = "admin",
                FailedAttempts = 0,
                IsLocked = false,
                LockUntil = null
            });

            // act
            var result = _service.CheckUserExists("asjaF");

            // assert
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.User);
            Assert.AreEqual("asjaF", result.User.Username);
        }
    }
}
