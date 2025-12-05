using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Services;
using System.Text.Json;

namespace TenderApp.Tests.Auth
{
    [TestClass]
    public class AuthService_CheckPasswordStrength_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();
        }


        [TestMethod]
        [DynamicData(nameof(GetSimplePasswordData), DynamicDataSourceType.Method)]
        public void CheckPasswordStrength_SimpleJson(string password, string username, bool expected)
        {
            var result = _service.CheckPasswordStrength(password, username);

            Assert.AreEqual(expected, result.Success);
        }

        public static IEnumerable<object[]> GetSimplePasswordData()
        {
            var path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "TestData",
                "PasswordSimple.json"
            );

            var json = File.ReadAllText(path);
            var items = JsonSerializer.Deserialize<List<SimplePasswordCase>>(json);

            return items.Select(i => new object[]
            {
                i.Password, i.Username, i.Expected
            });
        }

        public class SimplePasswordCase
        {
            public string Password { get; set; }
            public string Username { get; set; }
            public bool Expected { get; set; }
        }
    }
}
