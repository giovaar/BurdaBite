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
            try { Ejecutar(args); }
            catch (Exception error)
            {
                Diagnostico.RegistrarError("Inicio de BurdaBite", error);
                Environment.ExitCode = 1;
                MessageBox.Show("No se pudo iniciar BurdaBite. Revisa la configuración y los permisos de los archivos locales.", "BurdaBite");
            }
        }

        private static void Ejecutar(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            if (args is ["--diagnostico-azure", "publico" or "admin"])
            {
                Console.WriteLine(Tienda.DiagnosticarAzure(args[1] == "admin").GetAwaiter().GetResult());
                return;
            }
            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) =>
            {
                BurdaBite.Negocio.Diagnostico.RegistrarError("Application.ThreadException", e.Exception);
                MessageBox.Show(
                    $"Ocurrió un error inesperado. Los detalles técnicos se guardaron en:\n{BurdaBite.Negocio.Diagnostico.RutaLog}",
                    "BURDABITES", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                    BurdaBite.Negocio.Diagnostico.RegistrarError("AppDomain.UnhandledException", ex);
            };
            if (args is ["--aprovisionar-azure"])
            {
                var cadena = Environment.GetEnvironmentVariable("BURGERBITE_PROVISION_CONNECTION_STRING");
                if (Diagnostico.EsLocal(cadena))
                {
                    MessageBox.Show("El aprovisionamiento de esta aplicación requiere una identidad de Azure SQL.");
                    return;
                }
                using var acceso = new FormularioAcceso((usuario, clave) => Administracion.AprovisionarAzure(cadena, usuario, clave));
                acceso.ShowDialog();
                return;
            }
            Application.Run(new FormularioPrincipal(Tienda.Abrir(OrigenDatos.Azure)));
        }
    }
}
