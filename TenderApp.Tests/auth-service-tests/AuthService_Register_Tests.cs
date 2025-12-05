using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Services;
using TenderApp.Data;
using TenderApp.Models;
using TenderApp.Utils;

namespace TenderApp.Tests.Auth
{
    [TestClass]
    [DoNotParallelize]
    public class AuthService_Register_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();
            Database.Users.Clear();
        }

        // -------------------------------------------------------------
        [TestMethod]
        public void Register_ShouldFail_WhenUsernameInvalid()
        {
            // username too short
            var result = _service.Register("ab", "Password123!", "admin");

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Korisničko ime mora imati najmanje 3 karaktera.", result.Message);
        }

        // -------------------------------------------------------------
        [TestMethod]
        public void Register_ShouldFail_WhenPasswordWeak()
        {
            // Weak password: no uppercase, too short, etc.
            var result = _service.Register("asjaF", "test", "admin");

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Lozinka mora imati najmanje 10 karaktera.", result.Message);
        }

        // -------------------------------------------------------------
        [TestMethod]
        public void Register_ShouldFail_WhenRoleInvalid()
        {
            // Role must be: admin, supplier, guest
            var result = _service.Register("asjaF", "Password123!", "owner");

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Uloga nije validna.", result.Message);
        }

        // -------------------------------------------------------------
        [TestMethod]
        public void Register_ShouldSucceed_WhenAllInputValid()
        {
            var result = _service.Register("asjaF", "Password123!", "admin");

            Assert.IsTrue(result.Success);
            Assert.AreEqual("Registracija uspješna!", result.Message);
            Assert.IsNotNull(result.User);

            // Database should now contain the new user
            Assert.AreEqual(1, Database.Users.Count);

            var user = Database.Users[0];

            Assert.AreEqual("asjaF".ToLower(), user.Username);
            Assert.AreEqual("admin", user.Role);
            Assert.AreEqual(0, user.FailedAttempts);
            Assert.IsFalse(user.IsLocked);
        }
    }
}
