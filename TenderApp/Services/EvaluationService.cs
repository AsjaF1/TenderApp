using TenderApp.Data;
using TenderApp.Models;

namespace TenderApp.Services
{
    public class EvaluationService
    {
        public Offer? Evaluate(int tenderId)
        {
            var offers = Database.Offers.Where(o => o.TenderId == tenderId).ToList();
            if (!offers.Any()) return null;

            // Težinski faktori
            const double priceWeight = 0.5;
            const double timeWeight  = 0.3;
            const double repWeight   = 0.2;

            Offer? best = null;
            double bestScore = -1;

            foreach (var offer in offers)
            {
                double priceScore = CalculatePriceScore(offer.Amount, offers);
                double timeScore  = offer.DeliveryDays > 0 ? 100.0 / offer.DeliveryDays : 0;
                double repScore   = offer.SupplierReputation;

                double total =
                    priceScore * priceWeight +
                    timeScore  * timeWeight +
                    repScore   * repWeight;

                // Tiebreaker: niža cijena pobjeđuje
                if (Math.Abs(total - bestScore) < 0.0001)
                {
                    if (offer.Amount < best!.Amount)
                        best = offer;
                }
                else if (total > bestScore)
                {
                    bestScore = total;
                    best = offer;
                }
            }

            return best;
        }

        private double CalculatePriceScore(double amount, List<Offer> offers)
        {
            double min = offers.Min(o => o.Amount);
            return min / amount * 100; // niža cijena = veći score
        }
    }
}
