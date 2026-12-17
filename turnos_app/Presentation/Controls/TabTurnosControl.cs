using TurnosApp.Application.DTOs;
using TurnosApp.Domain.Catalogos;
using TurnosApp.Domain.Entities;
using TurnosApp.Domain.Enums;
using TurnosApp.Presentation.Helpers;

namespace TurnosApp.Presentation.Controls;

/// <summary>
/// Pestaña modular para búsqueda, visualización y eliminación de turnos médicos.
/// </summary>
public sealed class TabTurnosControl : UserControl
{
    private readonly AutoCompleteStringCollection _sugerenciasEspecialidad = new();
    private readonly ComboBox _cmbCriterio = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtBusqueda = new();
    private readonly Button _btnConsultar = new() { Text = "Consultar" };
    private readonly Button _btnVerTodos = new() { Text = "Ver Todos" };
    private readonly Button _btnEliminar = new() { Text = "Eliminar Paciente" };
    private readonly DataGridView _dgvTurnos = new();
    private readonly Label _lblResumenTurnos = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };

    public event EventHandler<(CriterioBusqueda Criterio, string Valor)>? ConsultarSolicitado;
    public event EventHandler? VerTodosSolicitado;
    public event EventHandler<TurnoPaciente?>? EliminarSolicitado;

    public TabTurnosControl(bool esAdministrador)
    {
        Dock = DockStyle.Fill;
        ConstruirInterfaz(esAdministrador);
        CargarCriterios();
        SuscribirEventos();
    }

    public void MostrarTurnos(TurnoPaciente[] turnos, ResumenTurnos resumen, bool mostrarValores)
    {
        _dgvTurnos.Rows.Clear();

        for (int i = 0; i < turnos.Length; i++)
        {
            TurnoPaciente t = turnos[i];
            (string dia, string horario) = CatalogoClinica.ObtenerEtiquetaTurno(t.IndiceDia, t.IndiceHorario);

            int rowIndex = _dgvTurnos.Rows.Add(
                t.Cedula,
                t.NombreCompleto,
                t.Edad,
                t.Especialidad,
                $"${t.ValorConsulta:F2}",
                $"{t.Jornada} ({t.DescripcionJornada})",
                t.EsPrioritario ? "Sí" : "No",
                dia,
                horario);
            _dgvTurnos.Rows[rowIndex].Tag = t;
        }

        string textoBase =
            $"Mostrando: {resumen.Mostrados} turno(s) | Total registrados: {resumen.TotalRegistrados}/{resumen.CapacidadMaxima} | " +
            $"Prioritarios: {resumen.Prioritarios}";

        _lblResumenTurnos.Text = mostrarValores
            ? $"{textoBase} | Recaudación: ${resumen.TotalRecaudado:F2}"
            : textoBase;
    }

    public void LimpiarBusqueda()
    {
        _txtBusqueda.Clear();
    }

    private void ConstruirInterfaz(bool esAdministrador)
    {
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        FlowLayoutPanel pnlBusqueda = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 0, 0, 8)
        };

        Label lblCriterio = new() { Text = "Consultar por:", AutoSize = true, Margin = new Padding(0, 7, 6, 0) };
        _cmbCriterio.Width = 140;
        _cmbCriterio.Margin = new Padding(0, 3, 8, 3);

        _txtBusqueda.Width = 230;
        _txtBusqueda.Margin = new Padding(0, 3, 8, 3);
        _txtBusqueda.PlaceholderText = "Ingrese cédula o especialidad...";

        UiStyles.EstilizarBoton(_btnConsultar, UiStyles.ColorPrimario, Color.White, 100);
        UiStyles.EstilizarBoton(_btnVerTodos, UiStyles.ColorSecundario, Color.White, 100);
        UiStyles.EstilizarBoton(_btnEliminar, UiStyles.ColorPeligro, Color.White, 145);
        _btnEliminar.Visible = esAdministrador;

        pnlBusqueda.Controls.Add(lblCriterio);
        pnlBusqueda.Controls.Add(_cmbCriterio);
        pnlBusqueda.Controls.Add(_txtBusqueda);
        pnlBusqueda.Controls.Add(_btnConsultar);
        pnlBusqueda.Controls.Add(_btnVerTodos);
        pnlBusqueda.Controls.Add(_btnEliminar);

        ConfigurarGridTurnos(esAdministrador);
        _lblResumenTurnos.Margin = new Padding(0, 8, 0, 0);

        layout.Controls.Add(pnlBusqueda, 0, 0);
        layout.Controls.Add(_dgvTurnos, 0, 1);
        layout.Controls.Add(_lblResumenTurnos, 0, 2);

        Controls.Add(layout);
    }

    private void ConfigurarGridTurnos(bool mostrarValores)
    {
        _dgvTurnos.Dock = DockStyle.Fill;
        _dgvTurnos.ReadOnly = true;
        _dgvTurnos.AllowUserToAddRows = false;
        _dgvTurnos.AllowUserToDeleteRows = false;
        _dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvTurnos.MultiSelect = false;
        _dgvTurnos.RowHeadersVisible = false;
        _dgvTurnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgvTurnos.BackgroundColor = Color.White;

        _dgvTurnos.Columns.Add("Cedula", "Cédula");
        _dgvTurnos.Columns.Add("Nombre", "Paciente");
        _dgvTurnos.Columns.Add("Edad", "Edad");
        _dgvTurnos.Columns.Add("Especialidad", "Especialidad");
        int colValorIndex = _dgvTurnos.Columns.Add("Valor", "Valor ($)");
        _dgvTurnos.Columns[colValorIndex].Visible = mostrarValores;
        _dgvTurnos.Columns.Add("Jornada", "Jornada");
        _dgvTurnos.Columns.Add("Prioritaria", "Prioritaria");
        _dgvTurnos.Columns.Add("Dia", "Día");
        _dgvTurnos.Columns.Add("Horario", "Horario");
    }

    private void CargarCriterios()
    {
        foreach (string especialidad in CatalogoClinica.Especialidades)
        {
            _sugerenciasEspecialidad.Add(especialidad);
        }

        _cmbCriterio.Items.Add("Cédula");
        _cmbCriterio.Items.Add("Especialidad");
        _cmbCriterio.SelectedIndex = 0;
    }

    private void SuscribirEventos()
    {
        _cmbCriterio.SelectedIndexChanged += CmbCriterio_SelectedIndexChanged;
        _txtBusqueda.KeyDown += TxtBusqueda_KeyDown;
        _btnConsultar.Click += (_, _) => EmitirConsulta();
        _btnVerTodos.Click += (_, _) =>
        {
            _txtBusqueda.Clear();
            VerTodosSolicitado?.Invoke(this, EventArgs.Empty);
        };
        _btnEliminar.Click += (_, _) =>
        {
            TurnoPaciente? seleccionado = _dgvTurnos.SelectedRows.Count > 0
                ? _dgvTurnos.SelectedRows[0].Tag as TurnoPaciente
                : null;
            EliminarSolicitado?.Invoke(this, seleccionado);
        };
    }

    private void EmitirConsulta()
    {
        CriterioBusqueda criterio = _cmbCriterio.SelectedIndex == 0
            ? CriterioBusqueda.Cedula
            : CriterioBusqueda.Especialidad;
        ConsultarSolicitado?.Invoke(this, (criterio, _txtBusqueda.Text));
    }

    private void CmbCriterio_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_cmbCriterio.SelectedIndex == 1)
        {
            _txtBusqueda.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            _txtBusqueda.AutoCompleteSource = AutoCompleteSource.CustomSource;
            _txtBusqueda.AutoCompleteCustomSource = _sugerenciasEspecialidad;
            _txtBusqueda.PlaceholderText = "Ej. Medicina General, Pediatría...";
        }
        else
        {
            _txtBusqueda.AutoCompleteMode = AutoCompleteMode.None;
            _txtBusqueda.PlaceholderText = "Ingrese cédula de identidad...";
        }
    }

    private void TxtBusqueda_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            EmitirConsulta();
        }
    }
}
