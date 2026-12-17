using TurnosApp.Domain.Catalogos;
using TurnosApp.Presentation.Helpers;

namespace TurnosApp.Presentation.Controls;

/// <summary>
/// Pestaña modular para visualizar la matriz bidimensional de disponibilidad.
/// </summary>
public sealed class TabMatrizControl : UserControl
{
    private readonly DataGridView _dgvMatriz = new();
    private readonly Label _lblResumenMatriz = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
    private readonly Button _btnReporteMatricial = new() { Text = "Ver Reporte Matricial" };

    public event EventHandler<(int IndiceDia, int IndiceHorario)>? CeldaDobleClic;
    public event EventHandler? ReporteMatricialSolicitado;

    public TabMatrizControl(bool esAdministrador)
    {
        Dock = DockStyle.Fill;
        ConstruirInterfaz(esAdministrador);
        SuscribirEventos();
    }

    public void ActualizarMatriz(bool[,] matriz, int disponibles, int capacidadMaxima)
    {
        _dgvMatriz.Rows.Clear();

        for (int fila = 0; fila < matriz.GetLength(0); fila++)
        {
            int rowIndex = _dgvMatriz.Rows.Add();
            DataGridViewRow row = _dgvMatriz.Rows[rowIndex];
            row.Cells[0].Value = CatalogoClinica.DiasSemana[fila];
            row.Cells[0].Style.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            row.Cells[0].Style.BackColor = Color.FromArgb(240, 243, 248);

            for (int col = 0; col < matriz.GetLength(1); col++)
            {
                bool libre = matriz[fila, col];
                DataGridViewCell cell = row.Cells[col + 1];
                cell.Value = libre ? "Disponible" : "Ocupado";
                cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                cell.Style.BackColor = libre ? UiStyles.ColorDisponibleFondo : UiStyles.ColorOcupadoFondo;
                cell.Style.ForeColor = libre ? UiStyles.ColorDisponibleTexto : UiStyles.ColorOcupadoTexto;
            }
        }

        int ocupados = capacidadMaxima - disponibles;
        _lblResumenMatriz.Text = $"Disponibles: {disponibles} | Ocupados: {ocupados} | Total: {capacidadMaxima}";
    }

    private void ConstruirInterfaz(bool esAdministrador)
    {
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        string textoAyuda = esAdministrador
            ? "Intervalos de 30 minutos. Doble clic en 'Disponible' para cargar en el registro, o en 'Ocupado' para ver el detalle."
            : "Intervalos de 30 minutos. Doble clic en 'Ocupado' para ver los datos de la cita médica asignada.";

        Label lblAyuda = new()
        {
            Text = textoAyuda,
            AutoSize = true,
            ForeColor = UiStyles.ColorTextoSuave,
            Margin = new Padding(0, 0, 0, 8)
        };

        ConfigurarGridMatriz();

        FlowLayoutPanel pnlPie = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 8, 0, 0)
        };

        UiStyles.EstilizarBoton(_btnReporteMatricial, UiStyles.ColorEncabezado, Color.White, 175);
        _lblResumenMatriz.Margin = new Padding(12, 8, 0, 0);

        pnlPie.Controls.Add(_btnReporteMatricial);
        pnlPie.Controls.Add(_lblResumenMatriz);

        layout.Controls.Add(lblAyuda, 0, 0);
        layout.Controls.Add(_dgvMatriz, 0, 1);
        layout.Controls.Add(pnlPie, 0, 2);

        Controls.Add(layout);
    }

    private void ConfigurarGridMatriz()
    {
        _dgvMatriz.Dock = DockStyle.Fill;
        _dgvMatriz.ReadOnly = true;
        _dgvMatriz.AllowUserToAddRows = false;
        _dgvMatriz.AllowUserToDeleteRows = false;
        _dgvMatriz.AllowUserToResizeRows = false;
        _dgvMatriz.RowHeadersVisible = false;
        _dgvMatriz.SelectionMode = DataGridViewSelectionMode.CellSelect;
        _dgvMatriz.MultiSelect = false;
        _dgvMatriz.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        _dgvMatriz.ScrollBars = ScrollBars.Both;
        _dgvMatriz.BackgroundColor = Color.White;

        int colDiaIndex = _dgvMatriz.Columns.Add("Dia", "Día \\ Horario");
        _dgvMatriz.Columns[colDiaIndex].SortMode = DataGridViewColumnSortMode.NotSortable;
        _dgvMatriz.Columns[colDiaIndex].Width = 96;
        _dgvMatriz.Columns[colDiaIndex].Frozen = true;

        for (int col = 0; col < CatalogoClinica.HorariosAtencion.Length; col++)
        {
            string franja = CatalogoClinica.EsHorarioManana(col) ? "M" : "T";
            int indiceCol = _dgvMatriz.Columns.Add($"H{col}", $"{CatalogoClinica.HorariosAtencion[col]} ({franja})");
            _dgvMatriz.Columns[indiceCol].SortMode = DataGridViewColumnSortMode.NotSortable;
            _dgvMatriz.Columns[indiceCol].Width = 115;
        }
    }

    private void SuscribirEventos()
    {
        _btnReporteMatricial.Click += (_, _) => ReporteMatricialSolicitado?.Invoke(this, EventArgs.Empty);
        _dgvMatriz.CellDoubleClick += DgvMatriz_CellDoubleClick;
    }

    private void DgvMatriz_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex <= 0)
        {
            return;
        }

        CeldaDobleClic?.Invoke(this, (e.RowIndex, e.ColumnIndex - 1));
    }
}
