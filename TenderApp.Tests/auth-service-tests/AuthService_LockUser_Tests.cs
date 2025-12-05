using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Services;
using TenderApp.Data;
using TenderApp.Models;
using TenderApp.Utils;
using System;

namespace TenderApp.Tests.Auth
{
    [TestClass]
    [DoNotParallelize]
    public class AuthService_LockUser_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();
            Database.Users.Clear();
        }

        [TestMethod]
        public void LockUser_ShouldLockAccountAfterThreeFailedAttempts()
        {
            // Arrange
            var user = new User
            {
                Username = "asjaF",
                PasswordHash = HashHelper.HashPassword("CorrectPassword1!"),
                Role = "admin",
                FailedAttempts = 2, // već dva pogrešna pokušaja
                IsLocked = false
            };
            Database.Users.Add(user);

            // Act — treća pogrešna lozinka aktivira LockUser
            var result = _service.Login("asjaF", "WrongPassword!");

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsTrue(user.IsLocked);
            Assert.IsNotNull(user.LockUntil);
            Assert.IsTrue(result.Message!.Contains("Previše pogrešnih pokušaja"));
        }
    }
}
