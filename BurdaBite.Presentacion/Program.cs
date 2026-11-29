using BurdaBite.Formularios.Publico;
using BurdaBite.Formularios.Administracion;
using BurdaBite.Negocio;

namespace BurdaBite
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            if (args is ["--diagnostico-azure", "publico" or "admin"])
            {
                Console.WriteLine(Tienda.DiagnosticarAzure(args[1] == "admin").GetAwaiter().GetResult());
                return;
            }
            ApplicationConfiguration.Initialize();
            if (args is ["--aprovisionar-azure"])
            {
                using var acceso = new FormularioAcceso((usuario, clave) => Administracion.AprovisionarAzure(
                    Environment.GetEnvironmentVariable("BURGERBITE_PROVISION_CONNECTION_STRING"), usuario, clave));
                acceso.ShowDialog();
                return;
            }
            Application.Run(new FormularioPrincipal(Tienda.Abrir()));
        }
    }
}