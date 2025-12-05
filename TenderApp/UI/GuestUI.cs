using TenderApp.Services;

namespace TenderApp.UI
{
    public static class GuestUI
    {
        public static void Menu(TenderService service)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== GUEST MENI =====");
                Console.WriteLine("1) Prikaži aktivne tendere");
                Console.WriteLine("2) Pogledaj detalje tendera");
                Console.WriteLine("3) Odjava");

                Console.Write("\nOdaberi opciju: ");
                string choice = Console.ReadLine()!;

                switch (choice)
                {
                    case "1":
                        ListActiveTendersUI(service);
                        break;

                    case "2":
                        ShowTenderDetailsUI(service);
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("❗ Nevažeća opcija!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ================================================================= //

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
                Console.WriteLine($"Budžet: {t.Budget} KM");
                Console.WriteLine($"Rok: {t.Deadline:yyyy-MM-dd}");
                Console.WriteLine("----------------------------------------");
            }

            Console.ReadKey();
        }

        private static void ShowTenderDetailsUI(TenderService service)
        {
            Console.Clear();
            Console.WriteLine("=== DETALJI TENDERA ===");

            var tenders = service.GetActiveTenders();

            if (tenders.Count == 0)
            {
                Console.WriteLine("Nema aktivnih tendera.");
                Console.ReadKey();
                return;
            }

            Console.Write("Unesi ID tendera: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❗ Nevažeći ID!");
                Console.ReadKey();
                return;
            }

            var t = tenders.FirstOrDefault(t => t.Id == id);

            if (t == null)
            {
                Console.WriteLine("❗ Tender nije pronađen ili nije aktivan.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine("=== DETALJI TENDERA ===\n");
            Console.WriteLine($"ID: {t.Id}");
            Console.WriteLine($"Naziv: {t.Title}");
            Console.WriteLine($"Opis: {t.Description}");
            Console.WriteLine($"Budžet: {t.Budget} KM");
            Console.WriteLine($"Kategorija: {t.Category}");
            Console.WriteLine($"Rok: {t.Deadline:yyyy-MM-dd}");
            Console.WriteLine($"Status: {(t.IsActive ? "Aktivan" : "Neaktivan")}");
            Console.WriteLine("----------------------------------------");

            Console.ReadKey();
        }
    }
}
