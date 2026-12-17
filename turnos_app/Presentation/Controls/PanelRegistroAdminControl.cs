using System.Globalization;
using TurnosApp.Domain.Catalogos;
using TurnosApp.Domain.Entities;
using TurnosApp.Presentation.Helpers;

namespace TurnosApp.Presentation.Controls;

/// <summary>
/// Panel modular de registro de turnos médicos para el perfil Administrador.
/// </summary>
public sealed class PanelRegistroAdminControl : UserControl
{
    private readonly TextBox _txtCedula = new();
    private readonly TextBox _txtNombre = new();
    private readonly ComboBox _cmbEspecialidad = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtEdad = new();
    private readonly TextBox _txtValor = new();
    private readonly RadioButton _rbManana = new() { Text = "M - Mañana", Checked = true, AutoSize = true };
    private readonly RadioButton _rbTarde = new() { Text = "T - Tarde", AutoSize = true };
    private readonly CheckBox _chkPrioritario = new() { Text = "Atención prioritaria (Sí / No)", AutoSize = true };
    private readonly ComboBox _cmbDia = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cmbHorario = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label _lblEstadoEspacio = new() { AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
    private readonly Button _btnRegistrar = new() { Text = "Registrar Turno" };
    private readonly Button _btnLimpiar = new() { Text = "Limpiar" };
    private readonly Button _btnSalir = new() { Text = "Salir del Sistema" };

    public event EventHandler? RegistrarSolicitado;
    public event EventHandler? LimpiarEjecutado;
    public event EventHandler? SalirSolicitado;
    public event EventHandler<char>? JornadaCambiada;
    public event EventHandler<(int IndiceDia, int IndiceHorario)>? EspacioSeleccionadoCambiado;

    public PanelRegistroAdminControl()
    {
        Dock = DockStyle.Fill;
        ConstruirInterfaz();
        CargarCatalogos();
        SuscribirEventos();
    }

    public int IndiceDiaSeleccionado => _cmbDia.SelectedIndex;
    public int IndiceHorarioSeleccionado => _cmbHorario.SelectedIndex;

    public TurnoPaciente ConstruirTurnoDesdeFormulario()
    {
        string cedula = _txtCedula.Text;
        string nombre = _txtNombre.Text;
        string especialidad = _cmbEspecialidad.SelectedItem?.ToString() ?? string.Empty;

        int edad = int.Parse(_txtEdad.Text.Trim());
        decimal valorConsulta = decimal.Parse(
            _txtValor.Text.Trim(),
            NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture);

        char jornada = _rbManana.Checked ? 'M' : 'T';
        bool esPrioritario = _chkPrioritario.Checked;

        return new TurnoPaciente(
            cedula,
            nombre,
            especialidad,
            edad,
            valorConsulta,
            jornada,
            esPrioritario,
            _cmbDia.SelectedIndex,
            _cmbHorario.SelectedIndex);
    }

    public void SeleccionarEspacioDesdeMatriz(int indiceDia, int indiceHorario)
    {
        if (CatalogoClinica.EsHorarioManana(indiceHorario))
        {
            _rbManana.Checked = true;
        }
        else
        {
            _rbTarde.Checked = true;
        }

        _cmbDia.SelectedIndex = indiceDia;
        _cmbHorario.SelectedIndex = indiceHorario;
        _txtCedula.Focus();
    }

    public void ActualizarEstadoEspacio(bool disponible)
    {
        _lblEstadoEspacio.Text = disponible ? "Disponible" : "Ocupado";
        _lblEstadoEspacio.ForeColor = disponible
            ? Color.FromArgb(20, 120, 50)
            : Color.FromArgb(180, 30, 30);
    }

    public void MostrarEspacioFueraDeRango()
    {
        _lblEstadoEspacio.Text = "Fuera de rango";
        _lblEstadoEspacio.ForeColor = Color.DarkOrange;
    }

    public void LimpiarFormulario()
    {
        _txtCedula.Clear();
        _txtNombre.Clear();
        _cmbEspecialidad.SelectedIndex = 0;
        _txtEdad.Clear();
        _txtValor.Clear();
        _chkPrioritario.Checked = false;
        _rbManana.Checked = true;
        _cmbDia.SelectedIndex = 0;
        _cmbHorario.SelectedIndex = 0;
        _txtCedula.Focus();
    }

    private void ConstruirInterfaz()
    {
        GroupBox grp = new()
        {
            Text = "Registrar Turno (Administrador)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Padding = new Padding(12),
            BackColor = Color.White
        };

        TableLayoutPanel tabla = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 12,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        for (int i = 0; i < 11; i++)
        {
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        UiStyles.AgregarFilaCampo(tabla, 0, "Cédula:", _txtCedula);
        UiStyles.AgregarFilaCampo(tabla, 1, "Nombres:", _txtNombre);
        UiStyles.AgregarFilaCampo(tabla, 2, "Especialidad:", _cmbEspecialidad);
        UiStyles.AgregarFilaCampo(tabla, 3, "Edad:", _txtEdad);
        _txtValor.PlaceholderText = "Ej. 25.50";
        UiStyles.AgregarFilaCampo(tabla, 4, "Precio ($):", _txtValor);

        FlowLayoutPanel pnlJornada = new() { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Margin = new Padding(0, 4, 0, 4) };
        pnlJornada.Controls.Add(_rbManana);
        pnlJornada.Controls.Add(_rbTarde);
        tabla.Controls.Add(UiStyles.CrearEtiqueta("Jornada:"), 0, 5);
        tabla.Controls.Add(pnlJornada, 1, 5);

        tabla.Controls.Add(UiStyles.CrearEtiqueta("Prioridad:"), 0, 6);
        _chkPrioritario.Margin = new Padding(3, 6, 3, 6);
        tabla.Controls.Add(_chkPrioritario, 1, 6);

        UiStyles.AgregarFilaCampo(tabla, 7, "Día:", _cmbDia);
        UiStyles.AgregarFilaCampo(tabla, 8, "Horario (30 min):", _cmbHorario);

        tabla.Controls.Add(UiStyles.CrearEtiqueta("Disponibilidad:"), 0, 9);
        _lblEstadoEspacio.Margin = new Padding(3, 6, 3, 6);
        tabla.Controls.Add(_lblEstadoEspacio, 1, 9);

        FlowLayoutPanel pnlBotones = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(0, 12, 0, 0)
        };

        UiStyles.EstilizarBoton(_btnRegistrar, UiStyles.ColorPrimario, Color.White, 145);
        UiStyles.EstilizarBoton(_btnLimpiar, UiStyles.ColorNeutro, Color.Black, 95);
        UiStyles.EstilizarBoton(_btnSalir, UiStyles.ColorPeligro, Color.White, 145);

        pnlBotones.Controls.Add(_btnRegistrar);
        pnlBotones.Controls.Add(_btnLimpiar);
        pnlBotones.Controls.Add(_btnSalir);

        tabla.SetColumnSpan(pnlBotones, 2);
        tabla.Controls.Add(pnlBotones, 0, 10);

        grp.Controls.Add(tabla);
        Controls.Add(grp);
    }

    private void CargarCatalogos()
    {
        foreach (string especialidad in CatalogoClinica.Especialidades)
        {
            _cmbEspecialidad.Items.Add(especialidad);
        }
        _cmbEspecialidad.SelectedIndex = 0;

        foreach (string dia in CatalogoClinica.DiasSemana)
        {
            _cmbDia.Items.Add(dia);
        }

        for (int i = 0; i < CatalogoClinica.HorariosAtencion.Length; i++)
        {
            string franja = CatalogoClinica.EsHorarioManana(i) ? "Mañana" : "Tarde";
            _cmbHorario.Items.Add($"{CatalogoClinica.HorariosAtencion[i]} ({franja})");
        }

        _cmbDia.SelectedIndex = 0;
        _cmbHorario.SelectedIndex = 0;
    }

    private void SuscribirEventos()
    {
        _btnRegistrar.Click += (_, _) => RegistrarSolicitado?.Invoke(this, EventArgs.Empty);
        _btnLimpiar.Click += (_, _) =>
        {
            LimpiarFormulario();
            LimpiarEjecutado?.Invoke(this, EventArgs.Empty);
        };
        _btnSalir.Click += (_, _) => SalirSolicitado?.Invoke(this, EventArgs.Empty);

        _rbManana.CheckedChanged += JornadaRadio_CheckedChanged;
        _rbTarde.CheckedChanged += JornadaRadio_CheckedChanged;
        _cmbDia.SelectedIndexChanged += Espacio_SelectedIndexChanged;
        _cmbHorario.SelectedIndexChanged += Espacio_SelectedIndexChanged;
    }

    private void JornadaRadio_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton rb && !rb.Checked)
        {
            return;
        }

        if (_rbManana.Checked && !CatalogoClinica.EsHorarioManana(_cmbHorario.SelectedIndex))
        {
            _cmbHorario.SelectedIndex = 0;
        }
        else if (_rbTarde.Checked && CatalogoClinica.EsHorarioManana(_cmbHorario.SelectedIndex))
        {
            _cmbHorario.SelectedIndex = CatalogoClinica.IndiceInicioTarde;
        }

        char jornada = _rbManana.Checked ? 'M' : 'T';
        JornadaCambiada?.Invoke(this, jornada);
    }

    private void Espacio_SelectedIndexChanged(object? sender, EventArgs e)
    {
        EspacioSeleccionadoCambiado?.Invoke(this, (_cmbDia.SelectedIndex, _cmbHorario.SelectedIndex));
    }
}
