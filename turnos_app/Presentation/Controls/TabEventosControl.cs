using TurnosApp.Presentation.Helpers;

namespace TurnosApp.Presentation.Controls;

/// <summary>
/// Pestaña modular para mostrar el historial de eventos de dominio y de interfaz.
/// </summary>
public sealed class TabEventosControl : UserControl
{
    private readonly ListBox _lstEventos = new();

    public TabEventosControl()
    {
        Dock = DockStyle.Fill;
        ConstruirInterfaz();
    }

    public void RegistrarEvento(string mensaje)
    {
        string linea = $"[{DateTime.Now:HH:mm:ss}] {mensaje}";
        _lstEventos.Items.Insert(0, linea);
    }

    private void ConstruirInterfaz()
    {
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Label lblInfo = new()
        {
            Text = "Historial en tiempo real de eventos de dominio (GestorClinica) y eventos de interfaz de usuario:",
            AutoSize = true,
            ForeColor = UiStyles.ColorTextoSuave,
            Margin = new Padding(0, 0, 0, 8)
        };

        _lstEventos.Dock = DockStyle.Fill;
        _lstEventos.Font = new Font("Consolas", 9f);

        layout.Controls.Add(lblInfo, 0, 0);
        layout.Controls.Add(_lstEventos, 0, 1);

        Controls.Add(layout);
    }
}
