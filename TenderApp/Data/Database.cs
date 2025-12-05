using TenderApp.Models;

namespace TenderApp.Data
{
    public static class Database
    {
        public static List<User> Users = new();
        public static List<Tender> Tenders = new();
        public static List<Offer> Offers = new();

        public static void Initialize()
        {
            Users = new();
            Tenders = new();
            Offers = new();
        }
    }
}
