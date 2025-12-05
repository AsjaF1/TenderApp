using TenderApp.Data;

namespace TenderApp.Services
{
    public class ReportService
    {
        public void PrintReport()
        {
            int active = Database.Tenders.Count(t => t.IsActive);
            int closed = Database.Tenders.Count(t => !t.IsActive);

            double totalValue = Database.Tenders.Sum(t => t.Budget);

            int totalTenders = Database.Tenders.Count;
            int tendersWithOffers = Database.Offers
                .Select(o => o.TenderId)
                .Distinct()
                .Count();

            int unsuccessful = totalTenders - tendersWithOffers;

            Console.WriteLine("===== IZVJEŠTAJ O TENDERIMA =====");
            Console.WriteLine($"Aktivni tenderi: {active}");
            Console.WriteLine($"Završeni tenderi: {closed}");
            Console.WriteLine($"Ukupna vrijednost tendera: {totalValue} KM");
            Console.WriteLine($"Tenderi sa ponudama: {tendersWithOffers}");
            Console.WriteLine($"Neuspješni tenderi (bez ponuda): {unsuccessful}");
        }
    }
}
