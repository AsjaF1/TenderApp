using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using TenderApp.Models;
using TenderApp.Services;
using TenderApp.Data;
using System.Linq;

namespace TenderApp.Tests.Offer
{
    [TestClass]
    [DoNotParallelize]
    public class OfferServiceBasicTests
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
        public void ValidateOffers_ShouldReturnEmpty_WhenNoOffers()
        {
            var result = service.ValidateOffers();
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void ValidateOffers_ShouldRejectOffersOutside30PercentRange()
        {
            Database.Offers.Add(new Offer { TenderId = 1, Bidder = "Low", Price = 100m, Reputation = 3m, DeliveryDays = 30 });
            Database.Offers.Add(new Offer { TenderId = 2, Bidder = "High", Price = 120m, Reputation = 3m, DeliveryDays = 30 });
            Database.Offers.Add(new Offer { TenderId = 3, Bidder = "TooHigh", Price = 200m, Reputation = 3m, DeliveryDays = 30 });

            decimal avg = Database.Offers.Average(o => o.Price);
            decimal lowerLimit = avg * 0.7m;
            decimal upperLimit = avg * 1.3m;

            var valid = service.ValidateOffers();

            Assert.IsTrue(valid.All(o => o.Price >= lowerLimit && o.Price <= upperLimit));
            Assert.IsFalse(valid.Exists(o => o.Bidder == "TooHigh"));
        }

        [TestMethod]
        public void AddOffer_ShouldAddSingleOfferToDatabase()
        {
            service.AddOffer(1, "TestBidder", 100m, 3.5m, 20);

            Assert.AreEqual(1, Database.Offers.Count);
            Assert.AreEqual("TestBidder", Database.Offers[0].Bidder);
        }

        [TestMethod]
        public void ValidateOffers_ShouldSortByPriceReputationDeliveryDays()
        {
            Database.Offers.Add(new Offer { TenderId = 1, Bidder = "A", Price = 150m, Reputation = 5m, DeliveryDays = 20 });
            Database.Offers.Add(new Offer { TenderId = 1, Bidder = "B", Price = 120m, Reputation = 4m, DeliveryDays = 10 });
            Database.Offers.Add(new Offer { TenderId = 1, Bidder = "C", Price = 120m, Reputation = 3m, DeliveryDays = 5 });
            Database.Offers.Add(new Offer { TenderId = 1, Bidder = "D", Price = 100m, Reputation = 2m, DeliveryDays = 15 });

            var valid = service.ValidateOffers();

            Assert.AreEqual("D", valid[0].Bidder); // Najniža cijena
            Assert.AreEqual("B", valid[1].Bidder); // Ista cijena, viša reputacija
            Assert.AreEqual("C", valid[2].Bidder); // Ista cijena, niža reputacija
        }

        [TestMethod]
        public void ValidateOffers_ShouldRejectNonPositivePrice()
        {
            Database.Offers.Add(new Offer { TenderId = 6, Bidder = "ZeroPrice", Price = 0, Reputation = 3m, DeliveryDays = 10 });
            Database.Offers.Add(new Offer { TenderId = 7, Bidder = "NegativePrice", Price = -50, Reputation = 3m, DeliveryDays = 10 });
            Database.Offers.Add(new Offer { TenderId = 8, Bidder = "Valid", Price = 150, Reputation = 3m, DeliveryDays = 10 });

            var valid = service.ValidateOffers();

            Assert.IsFalse(valid.Exists(o => o.Price <= 0));
            Assert.IsTrue(valid.Exists(o => o.Bidder == "Valid"));
        }

        [TestMethod]
        public void ValidateOffers_ShouldRejectLowReputationHighPrice()
        {
            Database.Offers.Add(new Offer { TenderId = 4, Bidder = "LowRepHighPrice", Price = 200m, Reputation = 1m, DeliveryDays = 30 });
            Database.Offers.Add(new Offer { TenderId = 5, Bidder = "Normal", Price = 150m, Reputation = 3m, DeliveryDays = 30 });

            var valid = service.ValidateOffers();

            Assert.IsFalse(valid.Exists(o => o.Bidder == "LowRepHighPrice"));
            Assert.IsTrue(valid.Exists(o => o.Bidder == "Normal"));
        }

        [TestMethod]
        public void GetAll_ShouldReturnSameOffersAsAdded()
        {
            service.AddOffer(1, "Bidder1", 100m);
            service.AddOffer(2, "Bidder2", 200m);

            var all = service.GetAll();

            Assert.AreEqual(2, all.Count);
            Assert.IsTrue(all.Any(o => o.Bidder == "Bidder1"));
            Assert.IsTrue(all.Any(o => o.Bidder == "Bidder2"));
        }


    }
}