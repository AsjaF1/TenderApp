using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenderApp.Data;
using TenderApp.Models;
using TenderApp.Services;

namespace TenderAppTest
{
    [TestClass]
    public class OfferServiceExceptionTests
    {
        private OfferService service;

        [TestInitialize]
        public void Setup()
        {
            Database.Offers = new List<Offer>();
            service = new OfferService();
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddOffer_WithNullBidder_ShouldThrowException()
        {
            // Arrange & Act
            service.AddOffer(1, null, 100m);

            // Assert je u ExpectedException atributu
        }

        [TestMethod]
        public void ValidateOffers_WithNullDatabase_ShouldHandleGracefully()
        {
            // Arrange
            Database.Offers = null;

            // Act
            var result = service.ValidateOffers();

            // Assert - Ne bi trebao baciti izuzetak
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void ValidateOffers_WithEmptyDatabase_ShouldReturnEmptyList()
        {
            // Arrange
            Database.Offers.Clear();

            // Act
            var result = service.ValidateOffers();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }
    }

}
