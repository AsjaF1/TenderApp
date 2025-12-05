using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Services;
using TenderApp.Data;
using TenderApp.Models;
using TenderApp.Utils;
using System;

namespace TenderApp.Tests.Auth
{
    [TestClass]
    public class AuthService_CheckLockStatus_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();
            Database.Users.Clear();
        }

        private User AddLockedUser(bool expiredLock)
        {
            var user = new User
            {
                Username = "asjaF",
                PasswordHash = HashHelper.HashPassword("Password123!"),
                Role = "admin",
                FailedAttempts = 3,
                IsLocked = true,
                LockUntil = expiredLock ? DateTime.Now.AddMinutes(-1) : DateTime.Now.AddMinutes(5)
            };

            Database.Users.Add(user);
            return user;
        }

        // ---------------------------------------------------------------
        [TestMethod]
        [DoNotParallelize]
        public void CheckLockStatus_ShouldFail_WhenLockActive()
        {
            AddLockedUser(expiredLock: false);

            var result = _service.Login("asjaF", "Password123!");

            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message!.Contains("Nalog je zaključan"));
        }

        // ---------------------------------------------------------------
        [TestMethod]
        [DoNotParallelize]
        public void CheckLockStatus_ShouldResetLock_WhenLockExpired()
        {
            var user = AddLockedUser(expiredLock: true);

            var result = _service.Login("asjaF", "Password123!");

            Assert.IsTrue(result.Success);
            Assert.AreEqual(0, user.FailedAttempts);
            Assert.IsFalse(user.IsLocked);
            Assert.IsNull(user.LockUntil);
        }

        // ---------------------------------------------------------------
        [TestMethod]
        [DoNotParallelize]
        public void CheckLockStatus_ShouldPass_WhenUserNotLocked()
        {
            Database.Users.Add(new User
            {
                Username = "asjaF",
                PasswordHash = HashHelper.HashPassword("Password123!"),
                Role = "admin",
                FailedAttempts = 0,
                IsLocked = false,
                LockUntil = null
            });

            var result = _service.Login("asjaF", "Password123!");

            Assert.IsTrue(result.Success);
        }
    }
}
