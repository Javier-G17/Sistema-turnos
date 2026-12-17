namespace TurnosApp.Presentation.Helpers;

/// <summary>
/// Paleta de colores y métodos auxiliares compartidos para controles WinForms.
/// </summary>
public static class UiStyles
{
    public static readonly Color ColorEncabezado = Color.FromArgb(27, 58, 95);
    public static readonly Color ColorSubtituloEncabezado = Color.FromArgb(205, 222, 242);
    public static readonly Color ColorFondoApp = Color.FromArgb(245, 247, 250);
    public static readonly Color ColorPrimario = Color.FromArgb(25, 118, 210);
    public static readonly Color ColorPeligro = Color.FromArgb(198, 40, 40);
    public static readonly Color ColorSecundario = Color.FromArgb(75, 85, 99);
    public static readonly Color ColorNeutro = Color.FromArgb(230, 234, 240);
    public static readonly Color ColorAdvertencia = Color.FromArgb(245, 158, 11);
    public static readonly Color ColorTeal = Color.FromArgb(13, 148, 136);
    public static readonly Color ColorTextoSuave = Color.FromArgb(70, 80, 95);

    public static readonly Color ColorDisponibleFondo = Color.FromArgb(220, 245, 226);
    public static readonly Color ColorDisponibleTexto = Color.FromArgb(20, 90, 40);
    public static readonly Color ColorOcupadoFondo = Color.FromArgb(252, 224, 224);
    public static readonly Color ColorOcupadoTexto = Color.FromArgb(145, 28, 28);

    public static Label CrearEtiqueta(string texto)
    {
        return new Label
        {
            Text = texto,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 6, 6)
        };
    }

    public static void AgregarFilaCampo(TableLayoutPanel tabla, int fila, string etiqueta, Control control)
    {
        tabla.Controls.Add(CrearEtiqueta(etiqueta), 0, fila);
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(3, 4, 3, 4);
        tabla.Controls.Add(control, 1, fila);
    }

    public static void EstilizarBoton(Button boton, Color fondo, Color texto, int ancho, int alto = 32, Padding? margin = null)
    {
        boton.BackColor = fondo;
        boton.ForeColor = texto;
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        boton.Width = ancho;
        boton.Height = alto;
        boton.Cursor = Cursors.Hand;
        boton.Margin = margin ?? new Padding(0, 0, 8, 6);
    }
}
