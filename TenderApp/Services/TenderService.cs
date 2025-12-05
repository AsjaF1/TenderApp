using TenderApp.Data;
using TenderApp.Models;

namespace TenderApp.Services
{
    public class TenderService
    {
        // Dodavanje tendera uz validaciju + povratnu poruku
        public TenderResult CreateTender(string title, string description, double budget, DateTime deadline)
        {
            // 1. Validacija naziva
            if (string.IsNullOrWhiteSpace(title) || title.Length < 3)
                return new TenderResult(false, "Naziv tendera mora imati najmanje 3 karaktera.");

            // 2. Validacija opisa
            if (string.IsNullOrWhiteSpace(description) || description.Length < 5)
                return new TenderResult(false, "Opis tendera mora imati najmanje 5 karaktera.");

            // 3. Provjera duplikata
            if (Database.Tenders.Any(t => t.Title.ToLower() == title.ToLower()))
                return new TenderResult(false, "Tender sa ovim nazivom već postoji.");

            // 4. Validacija budžeta
            if (budget <= 0)
                return new TenderResult(false, "Budžet mora biti veći od 0.");

            // 5. Validacija roka
            if (deadline <= DateTime.Now)
                return new TenderResult(false, "Rok tendera mora biti u budućnosti.");

            // 6. Automatska kategorizacija
            string category = CategorizeTender(budget);

            // 7. Kreiranje tendera
            Database.Tenders.Add(new Tender
            {
                Id = Database.Tenders.Count + 1,
                Title = title,
                Description = description,
                Budget = budget,
                Deadline = deadline,
                Category = category,
                IsActive = true
            });

            return new TenderResult(true, $"Tender uspješno kreiran! Kategorija: {category}");
        }

        // Kategorizacija
        private string CategorizeTender(double budget)
        {
            if (budget < 5000) return "Mali tender";
            if (budget < 50000) return "Srednji tender";
            return "Veliki tender";
        }

        // Dohvatanje svih tendera
        public List<Tender> GetAllTenders()
        {
            return Database.Tenders;
        }

        // Dohvatanje aktivnih
        public List<Tender> GetActiveTenders()
        {
            return Database.Tenders
                .Where(t => t.IsActive && t.Deadline > DateTime.Now)
                .ToList();
        }

        // Dohvatanje ponuda za određeni tender
        public List<Offer> GetOffersForTender(int tenderId)
        {
            return Database.Offers
                .Where(o => o.TenderId == tenderId)
                .ToList();
        }

        // Brisanje tendera
        public TenderResult DeleteTender(int id)
        {
            var t = Database.Tenders.FirstOrDefault(t => t.Id == id);
            if (t == null)
                return new TenderResult(false, "Tender ne postoji.");

            Database.Tenders.Remove(t);
            return new TenderResult(true, "Tender uspješno obrisan.");
        }

        // Ažuriranje tendera
        public TenderResult UpdateTender(int id, string newTitle, double newBudget)
        {
            var t = Database.Tenders.FirstOrDefault(t => t.Id == id);
            if (t == null)
                return new TenderResult(false, "Tender ne postoji.");

            if (string.IsNullOrWhiteSpace(newTitle) || newTitle.Length < 3)
                return new TenderResult(false, "Naziv je neispravan.");

            if (newBudget <= 0)
                return new TenderResult(false, "Budžet je neispravan.");

            t.Title = newTitle;
            t.Budget = newBudget;
            t.Category = CategorizeTender(newBudget);

            return new TenderResult(true, "Tender uspješno ažuriran.");
        }
    }

    // Rezultat operacija nad tenderima
    public class TenderResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public TenderResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }
}
