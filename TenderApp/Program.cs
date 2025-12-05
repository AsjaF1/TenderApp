using TenderApp.Services;
using TenderApp.UI;

class Program
{
    static AuthService auth = new AuthService();
    static TenderService tenderService = new TenderService();
    static OfferService offerService = new OfferService();
    static ReportService reportService = new ReportService();
    static EvaluationService evaluationService = new EvaluationService();

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== TENDER APP =====");
            Console.WriteLine("1) Registracija");
            Console.WriteLine("2) Prijava");
            Console.WriteLine("3) Izlaz");
            Console.Write("Odaberi opciju: ");

            string choice = Console.ReadLine()!;

            switch (choice)
            {
                case "1":
                    AuthUI.Register(auth);
                    if (AuthUI.LoggedInUser != null)
                    {
                        OpenRoleMenu();
                    }
                    break;

                case "2":
                    AuthUI.Login(auth);
                    if (AuthUI.LoggedInUser != null)
                    {
                        OpenRoleMenu();
                    }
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

    // ================================================
    //  MENI PO ROLAMA
    // ================================================
    static void OpenRoleMenu()
    {
        var user = AuthUI.LoggedInUser!;

        switch (user.Role)
        {
            case "admin":
                AdminUI.Menu(tenderService, reportService);
                break;

            case "supplier":
                SupplierUI.Menu(tenderService, offerService, evaluationService, user.Username);
                break;

            case "guest":
                GuestUI.Menu(tenderService);
                break;

            default:
                Console.WriteLine("❗ Nepoznata uloga korisnika.");
                Console.ReadKey();
                break;
        }

        // Nakon izlaska iz menija → logout
        AuthUI.LoggedInUser = null;
    }
}
