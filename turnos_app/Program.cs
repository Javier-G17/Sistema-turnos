using TurnosApp.Application.Services;
using TurnosApp.Domain.Interfaces;
using TurnosApp.Infrastructure.Persistence;
using TurnosApp.Infrastructure.Security;
using TurnosApp.Presentation.Forms;

namespace TurnosApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Composición de dependencias (Composition Root)
        IRepositorioTurnos repositorio = new RepositorioTurnosJson();
        IGestorClinica gestor = new GestorClinica(repositorio);
        IAutenticacionService autenticacionService = new AutenticacionDemoService();
        ReporteClinicaService reporteService = new();

        while (true)
        {
            using FormLogin login = new(autenticacionService);
            if (login.ShowDialog() != DialogResult.OK || login.UsuarioAutenticado is null)
            {
                break;
            }

            using FormPrincipal principal = new(gestor, login.UsuarioAutenticado, reporteService);
            System.Windows.Forms.Application.Run(principal);

            if (!principal.CerrarSesionSolicitado)
            {
                break;
            }
        }
    }
}
