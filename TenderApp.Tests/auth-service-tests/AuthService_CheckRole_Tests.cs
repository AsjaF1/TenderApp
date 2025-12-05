using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Services;

namespace TenderApp.Tests.Auth
{
    [TestClass]
    public class AuthService_CheckRole_Tests
    {
        private AuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new AuthService();
        }

        [DataTestMethod]
        [DataRow("admin", true)]
        [DataRow("supplier", true)]
        [DataRow("guest", true)]
        [DataRow("owner", false)]
        [DataRow("manager", false)]
        [DataRow("123", false)]
        public void CheckRole_DataDriven(string role, bool expectedSuccess)
        {
            var result = _service.CheckRole(role);
            Assert.AreEqual(expectedSuccess, result.Success);
        }
    }
}
