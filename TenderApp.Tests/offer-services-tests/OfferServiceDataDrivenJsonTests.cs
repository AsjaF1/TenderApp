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
    public class OfferServiceDataDrivenJsonTests
    {
        private OfferService service;
        private const string JsonFilePath = "TestData/OfferTestData.json";

        [ClassInitialize]
        public static void ClassSetup(TestContext context)
        {
            Directory.CreateDirectory("TestData");

            var jsonContent = @"[
  {
    ""TenderId"": 1,
    ""Bidder"": ""JsonValid1"",
    ""Price"": 100,
    ""Reputation"": 3.5,
    ""DeliveryDays"": 25,
    ""ExpectedValid"": true
  },
  {
    ""TenderId"": 2,
    ""Bidder"": ""JsonTooHigh"",
    ""Price"": 400,
    ""Reputation"": 3.0,
    ""DeliveryDays"": 30,
    ""ExpectedValid"": false
  },
  {
    ""TenderId"": 3,
    ""Bidder"": ""JsonLowRep"",
    ""Price"": 180,
    ""Reputation"": 1.5,
    ""DeliveryDays"": 20,
    ""ExpectedValid"": false
  }
]";
            File.WriteAllText(JsonFilePath, jsonContent);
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
        [DynamicData(nameof(GetTestDataFromJson), DynamicDataSourceType.Method)]
        public void ValidateOffers_WithJsonData_ShouldValidateCorrectly(
            int tenderId, string bidder, decimal price, decimal reputation, int deliveryDays, bool expectedValid)
        {
            // Arrange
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

            // Act
            var valid = service.ValidateOffers();

            // Assert
            bool isValid = valid.Any(o => o.Bidder == bidder);
            Assert.AreEqual(expectedValid, isValid,
                $"JSON Test: Ponuda '{bidder}' sa cijenom {price} trebala biti {(expectedValid ? "validna" : "odbijena")}");
        }

        public static IEnumerable<object[]> GetTestDataFromJson()
        {
            if (!File.Exists(JsonFilePath))
                yield break;

            var jsonText = File.ReadAllText(JsonFilePath);

            // Jednostavno parsiranje JSON-a bez dodatnih biblioteka
            var entries = jsonText.Split(new[] { "},", "}" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var entry in entries)
            {
                if (!entry.Contains("TenderId")) continue;

                var tenderId = ExtractJsonValue(entry, "TenderId");
                var bidder = ExtractJsonValue(entry, "Bidder").Trim('"');
                var price = ExtractJsonValue(entry, "Price");
                var reputation = ExtractJsonValue(entry, "Reputation");
                var deliveryDays = ExtractJsonValue(entry, "DeliveryDays");
                var expectedValid = ExtractJsonValue(entry, "ExpectedValid").ToLower() == "true";

                yield return new object[]
                {
                    int.Parse(tenderId),
                    bidder,
                    decimal.Parse(price),
                    decimal.Parse(reputation),
                    int.Parse(deliveryDays),
                    expectedValid
                };
            }
        }

        private static string ExtractJsonValue(string json, string key)
        {
            var startKey = $"\"{key}\":";
            var startIndex = json.IndexOf(startKey) + startKey.Length;
            var remaining = json.Substring(startIndex).Trim();

            if (remaining.StartsWith("\""))
            {
                // String value
                remaining = remaining.Substring(1);
                var endIndex = remaining.IndexOf("\"");
                return remaining.Substring(0, endIndex).Trim().TrimEnd(',', ']');

            }
            else
            {
                // Numeric or boolean value
                var endIndex = remaining.IndexOfAny(new[] { ',', '\r', '\n', '}' });
                if (endIndex == -1) endIndex = remaining.Length;
                return remaining.Substring(0, endIndex).Trim().TrimEnd(',', ']');

            }
        }
    }

}
