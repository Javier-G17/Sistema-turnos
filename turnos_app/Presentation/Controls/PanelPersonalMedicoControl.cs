using TurnosApp.Presentation.Helpers;

namespace TurnosApp.Presentation.Controls;

/// <summary>
/// Panel modular de acciones rápidas para el perfil Personal Médico.
/// </summary>
public sealed class PanelPersonalMedicoControl : UserControl
{
    private readonly Button _btnVerTodos = new() { Text = "Ver Agenda Completa" };
    private readonly Button _btnPrioritarios = new() { Text = "Filtrar Turnos Prioritarios" };
    private readonly Button _btnMatriz = new() { Text = "Ver Reporte Matricial" };
    private readonly Button _btnSalir = new() { Text = "Salir del Sistema" };

    public event EventHandler? VerAgendaCompletaSolicitada;
    public event EventHandler? FiltrarPrioritariosSolicitado;
    public event EventHandler? ReporteMatricialSolicitado;
    public event EventHandler? SalirSolicitado;

    public PanelPersonalMedicoControl()
    {
        Dock = DockStyle.Fill;
        ConstruirInterfaz();
        SuscribirEventos();
    }

    private void ConstruirInterfaz()
    {
        GroupBox grp = new()
        {
            Text = "Panel de Personal Médico",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Padding = new Padding(14),
            BackColor = Color.White
        };

        TableLayoutPanel tabla = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
        };

        for (int i = 0; i < 6; i++)
        {
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Label lblInfoRol = new()
        {
            Text = "Modo de consulta clínica.\n\n" +
                   "Como Personal Médico puede:\n" +
                   "• Visualizar la agenda completa de turnos.\n" +
                   "• Consultar pacientes por cédula o especialidad.\n" +
                   "• Filtrar turnos con atención prioritaria.\n" +
                   "• Revisar la disponibilidad en intervalos de 30 minutos.\n\n" +
                   "Nota: El registro y cobro de nuevos turnos está reservado para el perfil Administrador.",
            AutoSize = true,
            MaximumSize = new Size(340, 0),
            ForeColor = Color.FromArgb(55, 65, 81),
            Margin = new Padding(0, 4, 0, 16)
        };

        UiStyles.EstilizarBoton(_btnVerTodos, UiStyles.ColorPrimario, Color.White, 330);
        UiStyles.EstilizarBoton(_btnPrioritarios, UiStyles.ColorTeal, Color.White, 330);
        UiStyles.EstilizarBoton(_btnMatriz, UiStyles.ColorEncabezado, Color.White, 330);
        UiStyles.EstilizarBoton(_btnSalir, UiStyles.ColorPeligro, Color.White, 330);

        tabla.Controls.Add(lblInfoRol, 0, 0);
        tabla.Controls.Add(_btnVerTodos, 0, 1);
        tabla.Controls.Add(_btnPrioritarios, 0, 2);
        tabla.Controls.Add(_btnMatriz, 0, 3);
        tabla.Controls.Add(_btnSalir, 0, 4);

        grp.Controls.Add(tabla);
        Controls.Add(grp);
    }

    private void SuscribirEventos()
    {
        _btnVerTodos.Click += (_, _) => VerAgendaCompletaSolicitada?.Invoke(this, EventArgs.Empty);
        _btnPrioritarios.Click += (_, _) => FiltrarPrioritariosSolicitado?.Invoke(this, EventArgs.Empty);
        _btnMatriz.Click += (_, _) => ReporteMatricialSolicitado?.Invoke(this, EventArgs.Empty);
        _btnSalir.Click += (_, _) => SalirSolicitado?.Invoke(this, EventArgs.Empty);
    }
}
