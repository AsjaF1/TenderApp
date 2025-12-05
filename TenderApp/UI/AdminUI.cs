using TenderApp.Services;

namespace TenderApp.UI
{
    public static class AdminUI
    {
        public static void Menu(TenderService service, ReportService reports)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== ADMIN MENI =====");
                Console.WriteLine("1) Kreiraj tender");
                Console.WriteLine("2) Prikaži sve tendere");
                Console.WriteLine("3) Ažuriraj tender");
                Console.WriteLine("4) Obriši tender");
                Console.WriteLine("5) Prikaži sve ponude za tender");
                Console.WriteLine("6) Izvještaj o tenderima");
                Console.WriteLine("7) Odjava");

                Console.Write("\nOdaberi opciju: ");
                string choice = Console.ReadLine()!;

                switch (choice)
                {
                    case "1":
                        CreateTenderUI(service);
                        break;

                    case "2":
                        ListAllTendersUI(service);
                        break;

                    case "3":
                        UpdateTenderUI(service);
                        break;

                    case "4":
                        DeleteTenderUI(service);
                        break;

                    case "5":
                        GetOffersForTenderUI(service);
                        break;

                    case "6":
                         Console.Clear();
                         reports.PrintReport();
                         Console.WriteLine("\nPritisni ENTER za povratak...");
                         Console.ReadKey();
                        break;

                    case "7":
                        return;

                    default:
                        Console.WriteLine("Nevažeća opcija!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // =================== UI METODE ======================= //

        private static void CreateTenderUI(TenderService service)
        {
            Console.Clear();
            Console.WriteLine("=== KREIRAJ TENDER ===");

            Console.Write("Naziv: ");
            string title = Console.ReadLine()!;

            Console.Write("Opis: ");
            string description = Console.ReadLine()!;

            Console.Write("Budžet: ");
            double budget;
            while (!double.TryParse(Console.ReadLine(), out budget))
            {
                Console.Write("❗ Pogrešan unos! Unesi broj: ");
            }

            Console.Write("Rok (yyyy-mm-dd): ");
            DateTime deadline;
            while (!DateTime.TryParse(Console.ReadLine(), out deadline))
            {
                Console.Write("❗ Pogrešan format datuma! Unesi ponovo: ");
            }

            var result = service.CreateTender(title, description, budget, deadline);

            Console.WriteLine($"\n{result.Message}");
            Console.ReadKey();
        }

        public static void ListAllTendersUI(TenderService service)
        {
            Console.Clear();
            Console.WriteLine("=== SVI TENDERI ===\n");

            var tenders = service.GetAllTenders();

            if (tenders.Count == 0)
            {
                Console.WriteLine("Nema tendera.");
                Console.ReadKey();
                return;
            }

            foreach (var t in tenders)
            {
                Console.WriteLine($"ID: {t.Id}");
                Console.WriteLine($"Naziv: {t.Title}");
                Console.WriteLine($"Opis: {t.Description}");
                Console.WriteLine($"Budžet: {t.Budget} KM");
                Console.WriteLine($"Kategorija: {t.Category}");
                Console.WriteLine($"Rok: {t.Deadline:yyyy-MM-dd}");
                Console.WriteLine($"Status: {(t.IsActive ? "Aktivan" : "Neaktivan")}");
                Console.WriteLine("----------------------------------------\n");
            }

            Console.ReadKey();
        }

        private static void UpdateTenderUI(TenderService service)
        {
            Console.Clear();
            Console.WriteLine("=== AŽURIRAJ TENDER ===");

            Console.Write("Unesi ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❗ Nevažeći ID!");
                Console.ReadKey();
                return;
            }

            Console.Write("Novi naziv: ");
            string newTitle = Console.ReadLine()!;

            Console.Write("Novi budžet: ");
            if (!double.TryParse(Console.ReadLine(), out double newBudget))
            {
                Console.WriteLine("❗ Nevažeći budžet!");
                Console.ReadKey();
                return;
            }

            var result = service.UpdateTender(id, newTitle, newBudget);

            Console.WriteLine($"\n{result.Message}");
            Console.ReadKey();
        }

private static void GetOffersForTenderUI(TenderService service)
        {
            Console.Clear();
            Console.WriteLine("=== PONUDE ZA TENDER ===");

            Console.Write("Unesi ID tendera: ");
            if (!int.TryParse(Console.ReadLine(), out int tenderId))
            {
                Console.WriteLine("❗ Nevažeći ID!");
                Console.ReadKey();
                return;
            }

            var offers = service.GetOffersForTender(tenderId);

            if (offers.Count == 0)
            {
                Console.WriteLine("Nema ponuda za ovaj tender.");
                Console.ReadKey();
                return;
            }

            foreach (var o in offers)
            {
                Console.WriteLine($"Dobavljač: {o.SupplierName}");
                Console.WriteLine($"Iznos ponude: {o.Amount} KM");
                Console.WriteLine($"Rok isporuke (dani): {o.DeliveryDays}");
                Console.WriteLine("----------------------------------------");
            }

            Console.ReadKey();
        }
        private static void DeleteTenderUI(TenderService service)
        {
            Console.Clear();
            Console.WriteLine("=== OBRIŠI TENDER ===");

            Console.Write("Unesi ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❗ Nevažeći ID!");
                Console.ReadKey();
                return;
            }

            var result = service.DeleteTender(id);

            Console.WriteLine($"\n{result.Message}");
            Console.ReadKey();
        }
    }
}
