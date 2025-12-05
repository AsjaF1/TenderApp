using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TenderApp.Data;
using TenderApp.Models;
using TenderApp.Services;

namespace TenderAppTest
{
    [TestClass]
    public class OfferServiceDataDrivenCsvTests
    {
        private OfferService service;
        private const string CsvFilePath = "TestData/OfferTestData.csv";

        [ClassInitialize]
        public static void ClassSetup(TestContext context)
        {
            Directory.CreateDirectory("TestData");

            var csvContent = @"TenderId,Bidder,Price,Reputation,DeliveryDays,ExpectedValid
1,ValidOffer1,100,3.0,30,true
2,TooExpensive,500,3.0,30,false
3,NegativePrice,-50,3.0,30,false
4,ZeroPrice,0,3.0,30,false
5,LowRepHighPrice,200,1.0,30,false
6,ValidOffer2,120,4.0,20,true
7,LongDeliveryLowPrice,80,3.0,70,false
8,HighRepExtreme,300,4.5,30,false";

            File.WriteAllText(CsvFilePath, csvContent);
        }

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
        [DataRow(1, "ValidOffer1", 100.0, 3.0, 30, true)]
        [DataRow(2, "TooExpensive", 500.0, 3.0, 30, false)]
        [DataRow(3, "NegativePrice", -50.0, 3.0, 30, false)]
        [DataRow(4, "ZeroPrice", 0.0, 3.0, 30, false)]
        [DataRow(5, "LowRepHighPrice", 20.0, 1.0, 30, false)]
        [DataRow(6, "ValidOffer2", 120.0, 4.0, 20, true)]
        public void ValidateOffers_WithDataRows_ShouldValidateCorrectly(
            int tenderId, string bidder, double priceDouble, double reputationDouble, int deliveryDays, bool expectedValid)
        {
            decimal price = (decimal)priceDouble;
            decimal reputation = (decimal)reputationDouble;

            // baseline za prosjek
            Database.Offers.Add(new Offer { TenderId = 100, Bidder = "Baseline1", Price = 100m, Reputation = 3m, DeliveryDays = 30 });
            Database.Offers.Add(new Offer { TenderId = 101, Bidder = "Baseline2", Price = 100m, Reputation = 3m, DeliveryDays = 30 });

            // test ponuda
            Database.Offers.Add(new Offer
            {
                TenderId = tenderId,
                Bidder = bidder,
                Price = price,
                Reputation = reputation,
                DeliveryDays = deliveryDays
            });

            var valid = service.ValidateOffers();

            bool isValid = valid.Any(o => o.Bidder == bidder);
            Assert.AreEqual(expectedValid, isValid,
                $"Ponuda '{bidder}' sa cijenom {price} trebala biti {(expectedValid ? "validna" : "odbijena")}");
        }

        [TestMethod]
        [DynamicData(nameof(GetTestDataFromCsv), DynamicDataSourceType.Method)]
        public void ValidateOffers_WithCsvData_ShouldValidateCorrectly(
            int tenderId, string bidder, decimal price, decimal reputation, int deliveryDays, bool expectedValid)
        {
            Database.Offers.Add(new Offer { TenderId = 100, Bidder = "Baseline1", Price = 100m, Reputation = 3m, DeliveryDays = 30 });
            Database.Offers.Add(new Offer { TenderId = 101, Bidder = "Baseline2", Price = 100m, Reputation = 3m, DeliveryDays = 30 });

            Database.Offers.Add(new Offer
            {
                TenderId = tenderId,
                Bidder = bidder,
                Price = price,
                Reputation = reputation,
                DeliveryDays = deliveryDays
            });

            var valid = service.ValidateOffers();

            bool isValid = valid.Any(o => o.Bidder == bidder);
            Assert.AreEqual(expectedValid, isValid,
                $"CSV Test: Ponuda '{bidder}' sa cijenom {price} trebala biti {(expectedValid ? "validna" : "odbijena")}");
        }

        public static IEnumerable<object[]> GetTestDataFromCsv()
        {
            if (!File.Exists(CsvFilePath))
                yield break;

            var lines = File.ReadAllLines(CsvFilePath).Skip(1);

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                yield return new object[]
                {
                    int.Parse(parts[0]),
                    parts[1],
                    decimal.Parse(parts[2]),
                    decimal.Parse(parts[3]),
                    int.Parse(parts[4]),
                    bool.Parse(parts[5])
                };
            }
        }
    }
}
