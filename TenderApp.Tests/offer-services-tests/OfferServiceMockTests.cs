using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenderApp.Data;
using TenderApp.Models;

namespace TenderAppTest
{
    public interface IOfferRepository
    {
        void Add(Offer offer);
        List<Offer> GetAll();
    }

    public class DatabaseOfferRepository : IOfferRepository
    {
        public void Add(Offer offer) => Database.Offers.Add(offer);
        public List<Offer> GetAll() => Database.Offers;
    }

    // Mock repository za testiranje
    public class MockOfferRepository : IOfferRepository
    {
        private List<Offer> _offers = new List<Offer>();
        public int AddCallCount { get; private set; }
        public int GetAllCallCount { get; private set; }

        public void Add(Offer offer)
        {
            AddCallCount++;
            _offers.Add(offer);
        }


        public List<Offer> GetAll()
        {
            GetAllCallCount++;
            return _offers;
        }



        public void SetupMockData(List<Offer> offers)
        {
            _offers = offers;
        }
    }

    // Refaktorisan OfferService koji koristi repository (za demonstraciju)
    public class OfferServiceWithDI
    {
        private readonly IOfferRepository _repository;

        public OfferServiceWithDI(IOfferRepository repository)
        {
            _repository = repository;
        }

        public void AddOffer(int tenderId, string bidder, decimal price, decimal reputation = 1.0m, int deliveryDays = 30)
        {
            _repository.Add(new Offer
            {
                TenderId = tenderId,
                Bidder = bidder,
                Price = price,
                Reputation = reputation,
                DeliveryDays = deliveryDays
            });
        }

        public List<Offer> GetAll() => _repository.GetAll();

        public int GetOfferCount() => _repository.GetAll().Count;
    }

    [TestClass]
    public class OfferServiceMockTests
    {
        [TestMethod]
        public void AddOffer_WithMockRepository_ShouldCallAddOnce()
        {
            // Arrange
            var mockRepo = new MockOfferRepository();
            var service = new OfferServiceWithDI(mockRepo);

            // Act
            service.AddOffer(1, "TestBidder", 100m);

            // Assert
            Assert.AreEqual(1, mockRepo.AddCallCount, "Add metoda treba biti pozvana tačno jednom");
            Assert.AreEqual(1, mockRepo.GetAll().Count);
        }

        [TestMethod]
        public void GetAll_WithMockRepository_ShouldReturnMockedData()
        {
            // Arrange
            var mockRepo = new MockOfferRepository();
            mockRepo.SetupMockData(new List<Offer>
            {
                new Offer { Bidder = "Mock1", Price = 100m },
                new Offer { Bidder = "Mock2", Price = 200m }
            });
            var service = new OfferServiceWithDI(mockRepo);

            // Act
            var result = service.GetAll();

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("Mock1", result[0].Bidder);
            Assert.AreEqual(1, mockRepo.GetAllCallCount, "GetAll treba biti pozvan jednom");
        }

        [TestMethod]
        public void GetOfferCount_WithMockRepository_ShouldReturnCorrectCount()
        {
            // Arrange
            var mockRepo = new MockOfferRepository();
            mockRepo.SetupMockData(new List<Offer>
            {
                new Offer { Bidder = "A", Price = 100m },
                new Offer { Bidder = "B", Price = 200m },
                new Offer { Bidder = "C", Price = 300m }
            });
            var service = new OfferServiceWithDI(mockRepo);

            // Act
            var count = service.GetOfferCount();

            // Assert
            Assert.AreEqual(3, count);
            Assert.AreEqual(1, mockRepo.GetAllCallCount);
        }

        [TestMethod]
        public void AddOffer_MultipleCallsWithMock_ShouldTrackCallCount()
        {
            // Arrange
            var mockRepo = new MockOfferRepository();
            var service = new OfferServiceWithDI(mockRepo);

            // Act
            service.AddOffer(1, "Bidder1", 100m);
            service.AddOffer(2, "Bidder2", 200m);
            service.AddOffer(3, "Bidder3", 300m);

            // Assert
            Assert.AreEqual(3, mockRepo.AddCallCount, "Add treba biti pozvan 3 puta");
            Assert.AreEqual(3, mockRepo.GetAll().Count);
        }
    }
}
