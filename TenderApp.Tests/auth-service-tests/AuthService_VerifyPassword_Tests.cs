using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Services;
using TenderApp.Data;
using TenderApp.Models;
using TenderApp.Utils;
using System;
using Moq;

namespace TenderApp.Tests.Auth
{

    public class FakeAuthService : AuthService
    {
        
        protected override AuthResult VerifyPassword(User user, string password)
        {
            
            return AuthResult.Ok();
        }
  

    [TestMethod]
        public void Login_ShouldUseFakeVerifyPassword()
        {
            var service = new FakeAuthService();

            Database.Users.Clear();
            Database.Users.Add(new User
            {
                Username = "asjaf",
                PasswordHash = "whatever",
                Role = "admin"
            });

            var result = service.Login("asjaF", "WRONGPASSWORD");

            Assert.IsTrue(result.Success);
        }
    }

    [TestClass]
    [DoNotParallelize]
    public class AuthService_VerifyPassword_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();
            Database.Users.Clear();
        }

        private User AddTestUser(string username = "asjaF", string password = "Password123!")
        {
            var user = new User
            {
                Username = username,
                PasswordHash = HashHelper.HashPassword(password),
                Role = "admin",
                FailedAttempts = 0,
                IsLocked = false,
                LockUntil = null
            };

            Database.Users.Add(user);
            return user;
        }

       


        // ---------------------------------------------------------------
        [TestMethod]
        public void VerifyPassword_ShouldReturnSuccess_WhenPasswordCorrect()
        {
            AddTestUser();

            var result = _service.Login("asjaF", "Password123!");

            Assert.IsTrue(result.Success);
        }

        // ---------------------------------------------------------------
        [TestMethod]
        public void VerifyPassword_ShouldIncreaseFailedAttempts_WhenPasswordIncorrect()
        {
            var user = AddTestUser();

            var result = _service.Login("asjaF", "WrongPass!");

            Assert.IsFalse(result.Success);
            Assert.AreEqual(1, user.FailedAttempts);
            Assert.IsTrue(result.Message!.Contains("Preostalo pokušaja"));
        }

        // ---------------------------------------------------------------
        [TestMethod]
        public void VerifyPassword_ShouldLockUserAfterThreeFailedAttempts()
        {
            var user = AddTestUser();

            // simulate 2 previous wrong attempts
            user.FailedAttempts = 2;

            var result = _service.Login("asjaF", "WrongPass!");

            Assert.IsFalse(result.Success);
            Assert.IsTrue(user.IsLocked);
            Assert.IsNotNull(user.LockUntil);
            Assert.IsTrue(result.Message!.Contains("Previše pogrešnih pokušaja"));
        }
    }
}
