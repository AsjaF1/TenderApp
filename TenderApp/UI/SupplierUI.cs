using TenderApp.Services;
using TenderApp.Data;

namespace TenderApp.UI
{
    public static class SupplierUI
    {
       public static void Menu(
    TenderService tenderService,
    OfferService offerService,
    EvaluationService evaluationService,
    string supplierUsername)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== SUPPLIER MENI =====");
                Console.WriteLine("1) Prikaži aktivne tendere");
                Console.WriteLine("2) Pošalji ponudu");
                Console.WriteLine("3) Moje ponude");
                Console.WriteLine("4) Rezultati tendera");
                Console.WriteLine("5) Odjava");


                Console.Write("\nOdaberi opciju: ");
                string choice = Console.ReadLine()!;

                switch (choice)
                {
                    case "1":
                        ListActiveTendersUI(tenderService);
                        break;

                    case "2":
                        SubmitOfferUI(tenderService, offerService, supplierUsername);
                        break;

                    case "3":
                        ListMyOffersUI(supplierUsername);
                        break;
                   case "4":
                         ShowTenderResultsUI(evaluationService, supplierUsername);
                      break;

                    case "5":
                    return;

                    default:
                        Console.WriteLine("❗ Nevažeća opcija!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ================================================================ //

        private static void ListActiveTendersUI(TenderService service)
        {
            Console.Clear();
            Console.WriteLine("=== AKTIVNI TENDERI ===\n");

            var tenders = service.GetActiveTenders();

            if (tenders.Count == 0)
            {
                Console.WriteLine("Nema aktivnih tendera.");
                Console.ReadKey();
                return;
            }

            foreach (var t in tenders)
            {
                Console.WriteLine($"ID: {t.Id}");
                Console.WriteLine($"Naziv: {t.Title}");
                Console.WriteLine($"Opis: {t.Description}");
                Console.WriteLine($"Budžet: {t.Budget} KM");
                Console.WriteLine($"Rok: {t.Deadline:yyyy-MM-dd}");
                Console.WriteLine("----------------------------------------");
            }

            Console.ReadKey();
        }

        // ================================================================ //

        private static void SubmitOfferUI(
            TenderService tenderService,
            OfferService offerService,
            string supplierName)
        {
            Console.Clear();
            Console.WriteLine("=== POŠALJI PONUDU ===");

            Console.Write("ID tendera: ");
            if (!int.TryParse(Console.ReadLine(), out int tenderId))
            {
                Console.WriteLine("❗ Neispravan ID!");
                Console.ReadKey();
                return;
            }

            Console.Write("Iznos ponude (KM): ");
            if (!double.TryParse(Console.ReadLine(), out double amount))
            {
                Console.WriteLine("❗ Neispravan iznos!");
                Console.ReadKey();
                return;
            }

            Console.Write("Rok isporuke (dani): ");
            if (!int.TryParse(Console.ReadLine(), out int deliveryDays))
            {
                Console.WriteLine("❗ Nevažeći unos!");
                Console.ReadKey();
                return;
            }

            Console.Write("Reputacija dobavljača (0-100): ");
            if (!int.TryParse(Console.ReadLine(), out int reputation))
            {
                Console.WriteLine("❗ Reputacija mora biti broj!");
                Console.ReadKey();
                return;
            }

            // --- poziv servisa ---
            var result = offerService.AddOffer(tenderId, supplierName, amount, deliveryDays, reputation);

            Console.WriteLine("\n" + result.Message);
            Console.ReadKey();
        }

        // ================================================================ //

        private static void ListMyOffersUI(string supplierName)
        {
            Console.Clear();
            Console.WriteLine("=== MOJE PONUDE ===\n");

            var offers = Database.Offers
                .Where(o => o.SupplierName.ToLower() == supplierName.ToLower())
                .ToList();

            if (offers.Count == 0)
            {
                Console.WriteLine("Nema nijedne vaše ponude.");
                Console.ReadKey();
                return;
            }

            foreach (var o in offers)
            {
                Console.WriteLine($"Offer ID: {o.Id}");
                Console.WriteLine($"Tender ID: {o.TenderId}");
                Console.WriteLine($"Iznos: {o.Amount} KM");
                Console.WriteLine($"Rok isporuke: {o.DeliveryDays} dana");
                Console.WriteLine($"Reputacija: {o.SupplierReputation}/100");
                Console.WriteLine("----------------------------------------");
            }

            Console.ReadKey();
        }

private static void ShowTenderResultsUI(EvaluationService evalService, string supplierName)
{
    Console.Clear();
    Console.WriteLine("=== REZULTATI TENDERA ===\n");

    Console.Write("Unesi ID tendera: ");
    if (!int.TryParse(Console.ReadLine(), out int tenderId))
    {
        Console.WriteLine("❗ Nevažeći ID!");
        Console.ReadKey();
        return;
    }

    // Evaluacija (pobjednička ponuda)
    var winner = evalService.Evaluate(tenderId);

    if (winner == null)
    {
        Console.WriteLine("Nema ponuda za ovaj tender.");
        Console.ReadKey();
        return;
    }

    // Ispis pobjednika
    Console.WriteLine("=== POBJEDNIČKA PONUDA ===");
    Console.WriteLine($"Dobavljač: {winner.SupplierName}");
    Console.WriteLine($"Cijena: {winner.Amount} KM");
    Console.WriteLine($"Rok isporuke: {winner.DeliveryDays} dana");
    Console.WriteLine($"Reputacija: {winner.SupplierReputation}/100");
    Console.WriteLine("----------------------------------------");

    // Da li je supplier pobijedio?
    if (winner.SupplierName.Equals(supplierName, StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("🎉 Čestitamo! Vaša ponuda je najbolja!");
    }
    else
    {
        Console.WriteLine("Vaša ponuda nije pobjednička.");
    }

    Console.ReadKey();
}


    }
}
