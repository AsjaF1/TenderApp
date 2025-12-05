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
    public class AuthService_Login_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();
            Database.Users.Clear();
        }

        private void AddTestUser(string username = "asjaF", string password = "Password123!")
        {
            Database.Users.Add(new User
            {
                Username = username,
                PasswordHash = HashHelper.HashPassword(password),
                Role = "admin",
                FailedAttempts = 0,
                IsLocked = false,
                LockUntil = null
            });
        }

        // ---------------------------------------------------------------------
        [TestMethod]
        public void Login_ShouldFail_WhenUserDoesNotExist()
        {
            var result = _service.Login("asjaF", "test123");

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Korisničko ime ne postoji.", result.Message);
        }

        // ---------------------------------------------------------------------
        [TestMethod]
        public void Login_ShouldFail_WhenUserLocked()
        {
            Database.Users.Add(new User
            {
                Username = "asjaF",
                PasswordHash = HashHelper.HashPassword("test123"),
                Role = "admin",
                FailedAttempts = 3,
                IsLocked = true,
                LockUntil = DateTime.Now.AddMinutes(3) // still locked
            });

            var result = _service.Login("asjaF", "test123");

            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message!.Contains("Nalog je zaključan"));
        }

        // ---------------------------------------------------------------------
        [TestMethod]
        public void Login_ShouldResetLock_WhenLockExpired()
        {
            Database.Users.Add(new User
            {
                Username = "asjaF",
                PasswordHash = HashHelper.HashPassword("Password123!"),
                Role = "admin",
                FailedAttempts = 3,
                IsLocked = true,
                LockUntil = DateTime.Now.AddMinutes(-1) // lock expired
            });

            var result = _service.Login("asjaF", "Password123!");

            Assert.IsTrue(result.Success);
            Assert.AreEqual(0, result.User!.FailedAttempts);
            Assert.IsFalse(result.User.IsLocked);
            Assert.IsNull(result.User.LockUntil);
        }

        // ---------------------------------------------------------------------
        [TestMethod]
        [DoNotParallelize]
        public void Login_ShouldFail_WhenIncorrectPassword()
        {
            AddTestUser(); // correct password = Password123!

            var result = _service.Login("asjaF", "WrongPassword");

            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message!.Contains("Pogrešna lozinka"));
            Assert.AreEqual(1, Database.Users[0].FailedAttempts);
        }


        // ---------------------------------------------------------------------
        [TestMethod]
        [DoNotParallelize]
        public void Login_ShouldFail_WhenIncorrectPasswordWithLowercase()
        {
            AddTestUser(); // correct password = Password123!

            var result = _service.Login("asjaF", "wrongwassword");

            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Message!.Contains("Pogrešna lozinka"));
            Assert.AreEqual(1, Database.Users[0].FailedAttempts);
        }

        // ---------------------------------------------------------------------
        [TestMethod]
        [DoNotParallelize]
        public void Login_ShouldSucceed_WhenCorrectPassword()
        {
            AddTestUser(); // stores correct hash

            var result = _service.Login("asjaF", "Password123!");

            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.User);
            Assert.AreEqual("asjaF", result.User.Username);
            Assert.AreEqual(0, result.User.FailedAttempts);
        }

        // ---------------------------------------------------------------------
        [TestMethod]
        public void Login_ShouldLockUserAfterThreeFailedAttempts()
        {
            // Arrange
            AddTestUser();

            var user = Database.Users[0];

            // simulate 2 bad attempts
            user.FailedAttempts = 2;

            // Act → third wrong attempt
            var result = _service.Login("asjaF", "WrongPassword");

            Assert.IsFalse(result.Success);
            Assert.IsTrue(user.IsLocked);
            Assert.IsNotNull(user.LockUntil);
            Assert.IsTrue(result.Message!.Contains("Previše pogrešnih pokušaja"));
        }
    }
}
