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
    public class AuthService_ResetLock_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();
            Database.Users.Clear();
        }

        [TestMethod]
        public void ResetLock_ShouldResetAllFields_WhenLockExpired()
        {
            // Arrange: user je zakljucan, ali je lock istekao
            var user = new User
            {
                Username = "asjaF",
                PasswordHash = HashHelper.HashPassword("Password123!"),
                Role = "admin",
                FailedAttempts = 3,
                IsLocked = true,
                LockUntil = DateTime.Now.AddMinutes(-1)  // isteklo
            };

            Database.Users.Add(user);

            // Act — Login poziva ResetLock indirectno
            var result = _service.Login("asjaF", "Password123!");

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(0, user.FailedAttempts);
            Assert.IsFalse(user.IsLocked);
            Assert.IsNull(user.LockUntil);
        }
    }
}
