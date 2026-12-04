using GestionPharmacie;

namespace GestionPharmacieApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        PharmacieContext.AssurerAdminParDefaut();
        Application.Run(new Form1());
    }
}