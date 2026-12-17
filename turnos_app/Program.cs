namespace TurnosApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        GestorClinica gestor = new();

        while (true)
        {
            using FormLogin login = new();
            if (login.ShowDialog() != DialogResult.OK || login.UsuarioAutenticado is null)
            {
                break;
            }

            using FormPrincipal principal = new(gestor, login.UsuarioAutenticado);
            Application.Run(principal);

            if (!principal.CerrarSesionSolicitado)
            {
                break;
            }
        }
    }
}
