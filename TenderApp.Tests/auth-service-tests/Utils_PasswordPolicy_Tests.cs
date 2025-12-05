using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Services;

namespace TenderApp.Tests.Utils
{
    [TestClass]
    [DoNotParallelize]
    public class Utils_PasswordPolicy_Tests
    {
        // ----------------------------------------------------------
        [TestMethod]
        public void Validate_ShouldFail_WhenTooShort()
        {
            var result = PasswordPolicy.Validate("Aa1!aaaaa", "user");
            Assert.IsFalse(result.IsStrong);
            Assert.AreEqual("Lozinka mora imati najmanje 10 karaktera.", result.ErrorMessage);
        }

        // ----------------------------------------------------------
        [TestMethod]
        public void Validate_ShouldFail_WhenNoUppercase()
        {
            var result = PasswordPolicy.Validate("aaaaaaaaa1!", "user");
            Assert.IsFalse(result.IsStrong);
            Assert.AreEqual("Lozinka mora sadržavati najmanje jedno veliko slovo.", result.ErrorMessage);
        }

        // ----------------------------------------------------------
        [TestMethod]
        public void Validate_ShouldFail_WhenNoLowercase()
        {
            var result = PasswordPolicy.Validate("AAAAAAAAA1!", "user");
            Assert.IsFalse(result.IsStrong);
            Assert.AreEqual("Lozinka mora sadržavati najmanje jedno malo slovo.", result.ErrorMessage);
        }

        // ----------------------------------------------------------
        [TestMethod]
        public void Validate_ShouldFail_WhenNoDigit()
        {
            var result = PasswordPolicy.Validate("Aaaaaaaa!!", "user");
            Assert.IsFalse(result.IsStrong);
            Assert.AreEqual("Lozinka mora sadržavati najmanje jedan broj.", result.ErrorMessage);
        }

        // ----------------------------------------------------------
        [TestMethod]
        public void Validate_ShouldFail_WhenNoSpecialChar()
        {
            var result = PasswordPolicy.Validate("Aaaaaaaa11", "user");
            Assert.IsFalse(result.IsStrong);
            Assert.AreEqual("Lozinka mora sadržavati barem jedan specijalni znak (!@#$%^&* itd.).", result.ErrorMessage);
        }

        // ----------------------------------------------------------

        // ----------------------------------------------------------
        [TestMethod]
        public void Validate_ShouldFail_WhenContainsUsername()
        {
            var result = PasswordPolicy.Validate("UserPassword1!", "user");
            Assert.IsFalse(result.IsStrong);
            Assert.AreEqual("Lozinka ne smije sadržavati korisničko ime.", result.ErrorMessage);
        }

        // ----------------------------------------------------------
        [TestMethod]
        public void Validate_ShouldFail_WhenRepeatingChars()
        {
            // više od 3 ista karaktera zaredom
            var result = PasswordPolicy.Validate("AAAAbbb11!", "username");
            Assert.IsFalse(result.IsStrong);
            Assert.AreEqual("Lozinka ne smije imati više od 3 ista karaktera zaredom.", result.ErrorMessage);
        }

        // ----------------------------------------------------------
        [TestMethod]
        public void Validate_ShouldPass_WhenAllConditionsMet()
        {
            var result = PasswordPolicy.Validate("ValidPass1!", "user");
            Assert.IsTrue(result.IsStrong);
            Assert.IsNull(result.ErrorMessage);
        }

        // ----------------------------------------------------------
        // DATA DRIVEN TESTING
        [DataTestMethod]
        [DataRow("StrongPass1!", "user")]
        [DataRow("Qwerty123!", "abc")]
        [DataRow("MyPassWord1@", "marko")]
        public void Validate_ShouldPass_ForMultipleValidPasswords(string password, string username)
        {
            var result = PasswordPolicy.Validate(password, username);
            Assert.IsTrue(result.IsStrong);
            Assert.IsNull(result.ErrorMessage);
        }
    }
}
