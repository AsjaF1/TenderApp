using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenderApp.Data;
using TenderApp.Models;
using TenderApp.Services;

namespace TenderApp.Tests.Offer
{
    [TestClass]
    [DoNotParallelize]
    public class OfferServiceAdditionalCoverageTests
    {
        private OfferService service;

        [TestInitialize]
        public void Setup()
        {
            Database.Offers = new List<Offer>();
            service = new OfferService();
        }

        [TestCleanup]
        public void Cleanup()
        {
            Database.Offers?.Clear();
        }

        [TestMethod]
        public void ValidateOffers_ShouldRejectHighReputationTooHighPrice()
        {
            Database.Offers.Add(new Offer { TenderId = 1, Bidder = "HighRepTooHigh", Price = 200m, Reputation = 4.5m, DeliveryDays = 30 });
            Database.Offers.Add(new Offer { TenderId = 2, Bidder = "Baseline1", Price = 100m, Reputation = 3m, DeliveryDays = 30 });
            Database.Offers.Add(new Offer { TenderId = 3, Bidder = "Baseline2", Price = 100m, Reputation = 3m, DeliveryDays = 30 });

            var valid = service.ValidateOffers();

            Assert.IsFalse(valid.Exists(o => o.Bidder == "HighRepTooHigh"));
        }

        [TestMethod]
        public void ValidateOffers_ShouldRejectVeryLongDeliveryWithLowPrice()
        {
            Database.Offers.Add(new Offer { TenderId = 1, Bidder = "TooLongDelivery", Price = 80m, Reputation = 3m, DeliveryDays = 95 });
            Database.Offers.Add(new Offer { TenderId = 2, Bidder = "GoodOffer", Price = 120m, Reputation = 3m, DeliveryDays = 30 });
            Database.Offers.Add(new Offer { TenderId = 3, Bidder = "AnotherGood", Price = 100m, Reputation = 3m, DeliveryDays = 40 });

            var valid = service.ValidateOffers();

            Assert.IsFalse(valid.Exists(o => o.Bidder == "TooLongDelivery"));
            Assert.IsTrue(valid.Exists(o => o.Bidder == "GoodOffer"));
        }

        [TestMethod]
        public void AddOffer_ShouldUseDefaultValues()
        {
            service.AddOffer(1, "TestBidder", 100m);

            Assert.AreEqual(1.0m, Database.Offers[0].Reputation);
            Assert.AreEqual(30, Database.Offers[0].DeliveryDays);
        }

        [TestMethod]
        public void GetAll_ShouldReturnAllOffers()
        {
            Database.Offers.Add(new Offer { TenderId = 1, Bidder = "A", Price = 100m });
            Database.Offers.Add(new Offer { TenderId = 2, Bidder = "B", Price = 200m });

            var result = service.GetAll();

            Assert.AreEqual(2, result.Count);
        }
    }
}
