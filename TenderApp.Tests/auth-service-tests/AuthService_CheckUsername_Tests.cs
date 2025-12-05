using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Services;
using TenderApp.Data;
using TenderApp.Models;

namespace TenderApp.Tests.Auth
{
    [TestClass]
    [DoNotParallelize]
    public class AuthService_CheckUsername_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();

            Database.Users.Clear();
            Database.Users.Add(new User
            {
                Username = "existing",
                PasswordHash = "abcA123?=)haha",
                Role = "guest"
            });
        }

      
        [DataTestMethod]
        [DataRow("", false)]            // prazno
        [DataRow("   ", false)]         // whitespace
        [DataRow("aa", false)]          // prekratko
        [DataRow("existing", false)]    // već postoji
        [DataRow("Existing", false)]    // case-insensitive provjera
        [DataRow("newuser", true)]      // validno
        [DataRow("user123", true)]      // validno
        [DataRow("abc", true)]          // minimalna dužina često 3

        public void CheckUsername_AllDataDriven(string username, bool expected)
        {
            var result = _service.CheckUsername(username);

            Assert.AreEqual(expected, result.Success);
        }
    }
}
