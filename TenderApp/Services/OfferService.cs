using TenderApp.Data;
using TenderApp.Models;

namespace TenderApp.Services
{
    public class OfferService
    {
        // Poboljšano dodavanje ponude sa svim validacijama
        public OfferResult AddOffer(int tenderId, string supplier, double amount, int deliveryDays, int reputation)
        {
            // 1. Tender postoji?
            var tender = Database.Tenders.FirstOrDefault(t => t.Id == tenderId);
            if (tender == null)
            {
                return new OfferResult
                {
                    Success = false,
                    Message = "Tender sa tim ID-om ne postoji."
                };
            }

            // 2. Tender aktivan?
            if (!tender.IsActive)
            {
                return new OfferResult
                {
                    Success = false,
                    Message = "Tender nije aktivan."
                };
            }

            // 3. Supplier
            if (string.IsNullOrWhiteSpace(supplier))
            {
                return new OfferResult
                {
                    Success = false,
                    Message = "Neispravan dobavljač."
                };
            }

            // 4. Cijena > 0?
            if (amount <= 0)
            {
                return new OfferResult
                {
                    Success = false,
                    Message = "Iznos ponude mora biti veći od 0."
                };
            }

            // 5. Rok isporuke validan?
            if (deliveryDays <= 0)
            {
                return new OfferResult
                {
                    Success = false,
                    Message = "Rok isporuke mora biti veći od 0 dana."
                };
            }

            // 6. Reputacija u rasponu?
            if (reputation < 0 || reputation > 100)
            {
                return new OfferResult
                {
                    Success = false,
                    Message = "Reputacija mora biti između 0 i 100."
                };
            }

            // 7. Supplier ne smije dati 2 ponude za isti tender
            bool alreadySubmitted = Database.Offers.Any(o =>
                o.TenderId == tenderId &&
                o.SupplierName.ToLower() == supplier.ToLower());

            if (alreadySubmitted)
            {
                return new OfferResult
                {
                    Success = false,
                    Message = "Već ste poslali ponudu za ovaj tender."
                };
            }

            // 8. Prosjek prije dodavanja
            double avg = GetAverageOffer(tenderId);

            if (avg != 0)
            {
                double diff = Math.Abs(amount - avg) / avg;

                if (diff > 0.30)
                {
                    return new OfferResult
                    {
                        Success = false,
                        Message = $"Ponuda odstupa više od 30% od prosjeka postojeće cijene ({avg:F2})."
                    };
                }
            }

            // 9. Kreiranje ponude
            var offer = new Offer
            {
                Id = Database.Offers.Count + 1,
                TenderId = tenderId,
                SupplierName = supplier,
                Amount = amount,
                DeliveryDays = deliveryDays,
                SupplierReputation = reputation
            };

            Database.Offers.Add(offer);

            return new OfferResult
            {
                Success = true,
                Message = $"Ponuda uspješno dodana! (ID ponude: {offer.Id})"
            };
        }

        // Prosjek cijena
        private double GetAverageOffer(int tenderId)
        {
            var offers = Database.Offers.Where(o => o.TenderId == tenderId).ToList();
            if (!offers.Any()) return 0;

            return offers.Average(o => o.Amount);
        }
    }
}
