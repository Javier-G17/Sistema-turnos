using System.Globalization;
using System.Text;

namespace TurnosApp;

/// <summary>
/// Interfaz gráfica principal (Windows Forms) para el sistema de gestión de turnos médicos.
/// Adapta sus controles según el perfil autenticado (Administrador o Personal Médico)
/// y gestiona eventos de dominio y de interfaz de usuario.
/// </summary>
public class FormPrincipal : Form
{
    private readonly GestorClinica _gestor;
    private readonly UsuarioSistema _usuarioActual;
    private readonly AutoCompleteStringCollection _sugerenciasEspecialidad = new();

    public bool CerrarSesionSolicitado { get; private set; }

    // Controles de sesión en encabezado
    private readonly Button _btnCerrarSesion = new() { Text = "Cerrar Sesión" };

    // Controles de registro (Administrador)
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

    // Controles específicos (Personal Médico)
    private readonly Button _btnMedicoVerTodos = new() { Text = "Ver Agenda Completa" };
    private readonly Button _btnMedicoPrioritarios = new() { Text = "Filtrar Turnos Prioritarios" };
    private readonly Button _btnMedicoMatriz = new() { Text = "Ver Reporte Matricial" };
    private readonly Button _btnMedicoSalir = new() { Text = "Salir del Sistema" };

    // Controles de consulta y listado
    private readonly ComboBox _cmbCriterio = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtBusqueda = new();
    private readonly Button _btnConsultar = new() { Text = "Consultar" };
    private readonly Button _btnVerTodos = new() { Text = "Ver Todos" };
    private readonly Button _btnEliminar = new() { Text = "Eliminar Paciente" };
    private readonly DataGridView _dgvTurnos = new();
    private readonly Label _lblResumenTurnos = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };

    // Controles de matriz de disponibilidad y log de eventos
    private readonly DataGridView _dgvMatriz = new();
    private readonly Label _lblResumenMatriz = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
    private readonly Button _btnReporteMatricial = new() { Text = "Ver Reporte Matricial" };
    private readonly ListBox _lstEventos = new();

    // Barra de estado
    private readonly StatusStrip _statusStrip = new();
    private readonly ToolStripStatusLabel _statusLabel = new();

    public FormPrincipal(GestorClinica gestor, UsuarioSistema usuarioActual)
    {
        _gestor = gestor;
        _usuarioActual = usuarioActual;

        ConfigurarFormulario();
        ConstruirInterfaz();
        CargarDatosIniciales();
        SuscribirEventos();
        ActualizarEstadoEspacioSeleccionado();
        ActualizarListadoTurnos(_gestor.ObtenerTodosLosTurnos());
        ActualizarMatrizDisponibilidad();

        RegistrarEnHistorialEventos($"[Sesión] Ingreso como {_usuarioActual.NombreRol} ({_usuarioActual.NombreUsuario}).");
    }

    private bool EsAdministrador => _usuarioActual.Rol == RolUsuario.Administrador;

    private void ConfigurarFormulario()
    {
        Text = $"Sistema de Gestión de Turnos Médicos - {_usuarioActual.NombreRol}";
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        Size = new Size(1220, 740);
        MinimumSize = new Size(1020, 650);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);
    }

    private void ConstruirInterfaz()
    {
        // Encabezado superior con usuario activo y botón Cerrar Sesión
        Panel panelHeader = new()
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = Color.FromArgb(27, 58, 95),
            Padding = new Padding(16, 10, 16, 8)
        };

        TableLayoutPanel headerLayout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        Panel pnlTitulos = new() { Dock = DockStyle.Fill };
        Label lblTitulo = new()
        {
            Text = "Sistema de Gestión de Turnos Médicos (Atención cada 30 min)",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            AutoSize = true,
            Dock = DockStyle.Top
        };

        Label lblSubtitulo = new()
        {
            Text = $"Sesión activa: {_usuarioActual.NombreCompleto} | Perfil: {_usuarioActual.NombreRol}",
            ForeColor = Color.FromArgb(205, 222, 242),
            Font = new Font("Segoe UI", 9f),
            AutoSize = true,
            Dock = DockStyle.Bottom
        };

        pnlTitulos.Controls.Add(lblSubtitulo);
        pnlTitulos.Controls.Add(lblTitulo);

        EstilizarBoton(_btnCerrarSesion, Color.FromArgb(245, 158, 11), Color.Black, 125);
        _btnCerrarSesion.Margin = new Padding(12, 6, 0, 0);

        headerLayout.Controls.Add(pnlTitulos, 0, 0);
        headerLayout.Controls.Add(_btnCerrarSesion, 1, 0);
        panelHeader.Controls.Add(headerLayout);

        // Barra de estado inferior
        _statusLabel.Text = $"Sesión iniciada como {_usuarioActual.NombreRol}. {_gestor.ContarCuposDisponibles()} cupos disponibles.";
        _statusStrip.Items.Add(_statusLabel);

        // Contenedor principal dividido en 2 columnas
        TableLayoutPanel layoutPrincipal = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(12)
        };
        layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 390));
        layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        GroupBox panelIzquierdo = EsAdministrador
            ? ConstruirPanelRegistro()
            : ConstruirPanelPersonalMedico();

        TabControl tabPrincipal = ConstruirPanelDerecho();

        layoutPrincipal.Controls.Add(panelIzquierdo, 0, 0);
        layoutPrincipal.Controls.Add(tabPrincipal, 1, 0);

        Controls.Add(layoutPrincipal);
        Controls.Add(panelHeader);
        Controls.Add(_statusStrip);
    }

    private GroupBox ConstruirPanelRegistro()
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

        AgregarFilaCampo(tabla, 0, "Cédula:", _txtCedula);
        AgregarFilaCampo(tabla, 1, "Nombres:", _txtNombre);
        AgregarFilaCampo(tabla, 2, "Especialidad:", _cmbEspecialidad);
        AgregarFilaCampo(tabla, 3, "Edad:", _txtEdad);
        _txtValor.PlaceholderText = "Ej. 25.50";
        AgregarFilaCampo(tabla, 4, "Precio ($):", _txtValor);

        FlowLayoutPanel pnlJornada = new() { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Margin = new Padding(0, 4, 0, 4) };
        pnlJornada.Controls.Add(_rbManana);
        pnlJornada.Controls.Add(_rbTarde);
        tabla.Controls.Add(CrearEtiqueta("Jornada:"), 0, 5);
        tabla.Controls.Add(pnlJornada, 1, 5);

        tabla.Controls.Add(CrearEtiqueta("Prioridad:"), 0, 6);
        _chkPrioritario.Margin = new Padding(3, 6, 3, 6);
        tabla.Controls.Add(_chkPrioritario, 1, 6);

        AgregarFilaCampo(tabla, 7, "Día:", _cmbDia);
        AgregarFilaCampo(tabla, 8, "Horario (30 min):", _cmbHorario);

        tabla.Controls.Add(CrearEtiqueta("Disponibilidad:"), 0, 9);
        _lblEstadoEspacio.Margin = new Padding(3, 6, 3, 6);
        tabla.Controls.Add(_lblEstadoEspacio, 1, 9);

        FlowLayoutPanel pnlBotones = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(0, 12, 0, 0)
        };

        EstilizarBoton(_btnRegistrar, Color.FromArgb(25, 118, 210), Color.White, 145);
        EstilizarBoton(_btnLimpiar, Color.FromArgb(230, 234, 240), Color.Black, 95);
        EstilizarBoton(_btnSalir, Color.FromArgb(198, 40, 40), Color.White, 145);

        pnlBotones.Controls.Add(_btnRegistrar);
        pnlBotones.Controls.Add(_btnLimpiar);
        pnlBotones.Controls.Add(_btnSalir);

        tabla.SetColumnSpan(pnlBotones, 2);
        tabla.Controls.Add(pnlBotones, 0, 10);

        grp.Controls.Add(tabla);
        return grp;
    }

    private GroupBox ConstruirPanelPersonalMedico()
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

        EstilizarBoton(_btnMedicoVerTodos, Color.FromArgb(25, 118, 210), Color.White, 330);
        EstilizarBoton(_btnMedicoPrioritarios, Color.FromArgb(13, 148, 136), Color.White, 330);
        EstilizarBoton(_btnMedicoMatriz, Color.FromArgb(27, 58, 95), Color.White, 330);
        EstilizarBoton(_btnMedicoSalir, Color.FromArgb(198, 40, 40), Color.White, 330);

        tabla.Controls.Add(lblInfoRol, 0, 0);
        tabla.Controls.Add(_btnMedicoVerTodos, 0, 1);
        tabla.Controls.Add(_btnMedicoPrioritarios, 0, 2);
        tabla.Controls.Add(_btnMedicoMatriz, 0, 3);
        tabla.Controls.Add(_btnMedicoSalir, 0, 4);

        grp.Controls.Add(tabla);
        return grp;
    }

    private TabControl ConstruirPanelDerecho()
    {
        TabControl tabs = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Point(10, 6)
        };

        TabPage tpTurnos = new("Turnos y Consultas") { BackColor = Color.White, Padding = new Padding(10) };
        TabPage tpMatriz = new("Matriz de Disponibilidad (30 min)") { BackColor = Color.White, Padding = new Padding(10) };
        TabPage tpEventos = new("Registro de Eventos") { BackColor = Color.White, Padding = new Padding(10) };

        ConstruirTabTurnos(tpTurnos);
        ConstruirTabMatriz(tpMatriz);
        ConstruirTabEventos(tpEventos);

        tabs.TabPages.Add(tpTurnos);
        tabs.TabPages.Add(tpMatriz);
        tabs.TabPages.Add(tpEventos);

        return tabs;
    }

    private void ConstruirTabTurnos(TabPage tab)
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

        EstilizarBoton(_btnConsultar, Color.FromArgb(25, 118, 210), Color.White, 100);
        EstilizarBoton(_btnVerTodos, Color.FromArgb(75, 85, 99), Color.White, 100);
        EstilizarBoton(_btnEliminar, Color.FromArgb(198, 40, 40), Color.White, 145);
        _btnEliminar.Visible = EsAdministrador;

        pnlBusqueda.Controls.Add(lblCriterio);
        pnlBusqueda.Controls.Add(_cmbCriterio);
        pnlBusqueda.Controls.Add(_txtBusqueda);
        pnlBusqueda.Controls.Add(_btnConsultar);
        pnlBusqueda.Controls.Add(_btnVerTodos);
        pnlBusqueda.Controls.Add(_btnEliminar);

        ConfigurarGridTurnos();

        _lblResumenTurnos.Margin = new Padding(0, 8, 0, 0);

        layout.Controls.Add(pnlBusqueda, 0, 0);
        layout.Controls.Add(_dgvTurnos, 0, 1);
        layout.Controls.Add(_lblResumenTurnos, 0, 2);

        tab.Controls.Add(layout);
    }

    private void ConstruirTabMatriz(TabPage tab)
    {
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        string textoAyuda = EsAdministrador
            ? "Intervalos de 30 minutos. Doble clic en 'Disponible' para cargar en el registro, o en 'Ocupado' para ver el detalle."
            : "Intervalos de 30 minutos. Doble clic en 'Ocupado' para ver los datos de la cita médica asignada.";

        Label lblAyuda = new()
        {
            Text = textoAyuda,
            AutoSize = true,
            ForeColor = Color.FromArgb(70, 80, 95),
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

        EstilizarBoton(_btnReporteMatricial, Color.FromArgb(27, 58, 95), Color.White, 175);
        _lblResumenMatriz.Margin = new Padding(12, 8, 0, 0);

        pnlPie.Controls.Add(_btnReporteMatricial);
        pnlPie.Controls.Add(_lblResumenMatriz);

        layout.Controls.Add(lblAyuda, 0, 0);
        layout.Controls.Add(_dgvMatriz, 0, 1);
        layout.Controls.Add(pnlPie, 0, 2);

        tab.Controls.Add(layout);
    }

    private void ConstruirTabEventos(TabPage tab)
    {
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Label lblInfo = new()
        {
            Text = "Historial en tiempo real de eventos de dominio (GestorClinica) y eventos de interfaz de usuario:",
            AutoSize = true,
            ForeColor = Color.FromArgb(70, 80, 95),
            Margin = new Padding(0, 0, 0, 8)
        };

        _lstEventos.Dock = DockStyle.Fill;
        _lstEventos.Font = new Font("Consolas", 9f);

        layout.Controls.Add(lblInfo, 0, 0);
        layout.Controls.Add(_lstEventos, 0, 1);

        tab.Controls.Add(layout);
    }

    private void ConfigurarGridTurnos()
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
        _dgvTurnos.Columns[colValorIndex].Visible = EsAdministrador;
        _dgvTurnos.Columns.Add("Jornada", "Jornada");
        _dgvTurnos.Columns.Add("Prioritaria", "Prioritaria");
        _dgvTurnos.Columns.Add("Dia", "Día");
        _dgvTurnos.Columns.Add("Horario", "Horario");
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

        for (int col = 0; col < GestorClinica.HorariosAtencion.Length; col++)
        {
            string franja = GestorClinica.EsHorarioManana(col) ? "M" : "T";
            int indiceCol = _dgvMatriz.Columns.Add($"H{col}", $"{GestorClinica.HorariosAtencion[col]} ({franja})");
            _dgvMatriz.Columns[indiceCol].SortMode = DataGridViewColumnSortMode.NotSortable;
            _dgvMatriz.Columns[indiceCol].Width = 115;
        }
    }

    private void CargarDatosIniciales()
    {
        foreach (string especialidad in GestorClinica.Especialidades)
        {
            _cmbEspecialidad.Items.Add(especialidad);
            _sugerenciasEspecialidad.Add(especialidad);
        }
        _cmbEspecialidad.SelectedIndex = 0;

        foreach (string dia in GestorClinica.DiasSemana)
        {
            _cmbDia.Items.Add(dia);
        }

        for (int i = 0; i < GestorClinica.HorariosAtencion.Length; i++)
        {
            string franja = GestorClinica.EsHorarioManana(i) ? "Mañana" : "Tarde";
            _cmbHorario.Items.Add($"{GestorClinica.HorariosAtencion[i]} ({franja})");
        }

        _cmbDia.SelectedIndex = 0;
        _cmbHorario.SelectedIndex = 0;

        _cmbCriterio.Items.Add("Cédula");
        _cmbCriterio.Items.Add("Especialidad");
        _cmbCriterio.SelectedIndex = 0;
    }

    private void SuscribirEventos()
    {
        // Suscripción a eventos de dominio de GestorClinica
        _gestor.TurnoRegistrado += Gestor_TurnoRegistrado;
        _gestor.TurnoEliminado += Gestor_TurnoEliminado;
        _gestor.DisponibilidadActualizada += Gestor_DisponibilidadActualizada;

        // Suscripción a eventos de controles WinForms comunes
        _btnCerrarSesion.Click += BtnCerrarSesion_Click;
        _btnConsultar.Click += BtnConsultar_Click;
        _btnVerTodos.Click += BtnVerTodos_Click;
        _btnReporteMatricial.Click += BtnReporteMatricial_Click;
        _cmbCriterio.SelectedIndexChanged += CmbCriterio_SelectedIndexChanged;
        _txtBusqueda.KeyDown += TxtBusqueda_KeyDown;
        _dgvMatriz.CellDoubleClick += DgvMatriz_CellDoubleClick;
        FormClosing += FormPrincipal_FormClosing;

        if (EsAdministrador)
        {
            _btnRegistrar.Click += BtnRegistrar_Click;
            _btnLimpiar.Click += BtnLimpiar_Click;
            _btnSalir.Click += BtnSalir_Click;
            _btnEliminar.Click += BtnEliminar_Click;
            _rbManana.CheckedChanged += Jornada_CheckedChanged;
            _rbTarde.CheckedChanged += Jornada_CheckedChanged;
            _cmbDia.SelectedIndexChanged += HorarioODia_SelectedIndexChanged;
            _cmbHorario.SelectedIndexChanged += HorarioODia_SelectedIndexChanged;
        }
        else
        {
            _btnMedicoVerTodos.Click += BtnVerTodos_Click;
            _btnMedicoPrioritarios.Click += BtnMedicoPrioritarios_Click;
            _btnMedicoMatriz.Click += BtnReporteMatricial_Click;
            _btnMedicoSalir.Click += BtnSalir_Click;
        }
    }

    // =========================================================
    // Manejadores de eventos de dominio (GestorClinica)
    // =========================================================

    private void Gestor_TurnoRegistrado(object? sender, TurnoRegistradoEventArgs e)
    {
        ActualizarListadoTurnos(_gestor.ObtenerTodosLosTurnos());
        _statusLabel.Text = $"Turno registrado: {e.Turno.NombreCompleto} ({e.Dia} {e.Horario}). Total: {e.TotalTurnos}/{e.CapacidadMaxima}.";
        RegistrarEnHistorialEventos($"[Dominio: TurnoRegistrado] {e.Turno.Cedula} - {e.Turno.NombreCompleto} ({e.Turno.Especialidad}) | {e.Dia} {e.Horario}");
    }

    private void Gestor_TurnoEliminado(object? sender, TurnoEliminadoEventArgs e)
    {
        ActualizarListadoTurnos(_gestor.ObtenerTodosLosTurnos());
        _statusLabel.Text = $"Turno eliminado: {e.Turno.NombreCompleto} ({e.Dia} {e.Horario}). Total: {e.TotalTurnos}/{e.CapacidadMaxima}.";
        RegistrarEnHistorialEventos($"[Dominio: TurnoEliminado] {e.Turno.Cedula} - {e.Turno.NombreCompleto} | {e.Dia} {e.Horario}");
    }

    private void Gestor_DisponibilidadActualizada(object? sender, DisponibilidadActualizadaEventArgs e)
    {
        ActualizarMatrizDisponibilidad();
        if (EsAdministrador)
        {
            ActualizarEstadoEspacioSeleccionado();
        }
        RegistrarEnHistorialEventos($"[Dominio: DisponibilidadActualizada] Libres: {e.CuposDisponibles} | Ocupados: {e.CuposOcupados}");
    }

    // =========================================================
    // Manejadores de eventos de interfaz gráfica (UI)
    // =========================================================

    private void BtnCerrarSesion_Click(object? sender, EventArgs e)
    {
        DialogResult confirmacion = MessageBox.Show(
            "¿Desea cerrar la sesión actual y regresar a la pantalla de inicio de sesión?",
            "Cerrar Sesión",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion == DialogResult.Yes)
        {
            CerrarSesionSolicitado = true;
            Close();
        }
    }

    private void BtnRegistrar_Click(object? sender, EventArgs e)
    {
        try
        {
            string cedula = _txtCedula.Text;
            string nombre = _txtNombre.Text;
            string especialidad = _cmbEspecialidad.SelectedItem?.ToString() ?? string.Empty;

            // Conversión explícita de enteros y decimales solicitada por el diseño
            int edad = int.Parse(_txtEdad.Text.Trim());
            decimal valorConsulta = decimal.Parse(
                _txtValor.Text.Trim(),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture);

            char jornada = _rbManana.Checked ? 'M' : 'T';
            bool esPrioritario = _chkPrioritario.Checked;
            int indiceDia = _cmbDia.SelectedIndex;
            int indiceHorario = _cmbHorario.SelectedIndex;

            if (!_gestor.EstaDisponible(indiceDia, indiceHorario))
            {
                (string dia, string horario) = _gestor.ObtenerEtiquetaTurno(indiceDia, indiceHorario);
                MessageBox.Show(
                    $"El turno del {dia} ({horario}) ya se encuentra ocupado. Seleccione otro horario.",
                    "Espacio ocupado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            TurnoPaciente nuevoTurno = new(
                cedula,
                nombre,
                especialidad,
                edad,
                valorConsulta,
                jornada,
                esPrioritario,
                indiceDia,
                indiceHorario);

            _gestor.RegistrarTurno(nuevoTurno);

            MessageBox.Show(
                $"Turno registrado correctamente para {nuevoTurno.NombreCompleto}.",
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LimpiarFormularioRegistro();
        }
        catch (FormatException)
        {
            MessageBox.Show(
                "Error de formato: verifique que la edad sea un número entero y el valor de consulta un decimal válido (ej. 25.50).",
                "Error de formato",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (OverflowException)
        {
            MessageBox.Show(
                "Error de desbordamiento: la edad o el valor de consulta exceden los límites permitidos.",
                "Error de desbordamiento",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (IndexOutOfRangeException)
        {
            MessageBox.Show(
                "Error de índice: el día o el horario seleccionado está fuera del rango válido de la matriz.",
                "Índice fuera de rango",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Validación de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnLimpiar_Click(object? sender, EventArgs e)
    {
        LimpiarFormularioRegistro();
        _statusLabel.Text = "Formulario de registro limpiado.";
        RegistrarEnHistorialEventos("[UI: Click] Botón Limpiar ejecutado.");
    }

    private void BtnSalir_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void BtnConsultar_Click(object? sender, EventArgs e)
    {
        try
        {
            int criterio = _cmbCriterio.SelectedIndex == 0 ? 1 : 2;
            TurnoPaciente[] resultados = _gestor.ConsultarTurnos(criterio, _txtBusqueda.Text);
            ActualizarListadoTurnos(resultados);

            string tipo = criterio == 1 ? "cédula" : "especialidad";
            _statusLabel.Text = $"Consulta por {tipo}: {resultados.Length} coincidencia(s) encontrada(s).";
            RegistrarEnHistorialEventos($"[UI: Click] Consulta por {tipo} ('{_txtBusqueda.Text.Trim()}') -> {resultados.Length} resultado(s).");
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Consulta de turnos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnVerTodos_Click(object? sender, EventArgs e)
    {
        _txtBusqueda.Clear();
        TurnoPaciente[] todos = _gestor.ObtenerTodosLosTurnos();
        ActualizarListadoTurnos(todos);
        _statusLabel.Text = $"Mostrando todos los turnos registrados ({todos.Length}).";
        RegistrarEnHistorialEventos($"[UI: Click] Visualización completa ({todos.Length} turnos).");
    }

    private void BtnEliminar_Click(object? sender, EventArgs e)
    {
        if (_dgvTurnos.SelectedRows.Count == 0 || _dgvTurnos.SelectedRows[0].Tag is not TurnoPaciente seleccionado)
        {
            MessageBox.Show(
                "Seleccione en la tabla el paciente o turno que desea eliminar.",
                "Eliminar paciente",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        (string dia, string horario) = _gestor.ObtenerEtiquetaTurno(seleccionado.IndiceDia, seleccionado.IndiceHorario);
        DialogResult confirmacion = MessageBox.Show(
            $"¿Está seguro de eliminar el turno de {seleccionado.NombreCompleto} (Cédula: {seleccionado.Cedula}) del {dia} ({horario})?",
            "Confirmar eliminación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _gestor.EliminarTurno(seleccionado.Cedula, seleccionado.IndiceDia, seleccionado.IndiceHorario);
            MessageBox.Show(
                "El turno del paciente ha sido eliminado correctamente.",
                "Eliminación exitosa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Error al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnMedicoPrioritarios_Click(object? sender, EventArgs e)
    {
        TurnoPaciente[] prioritarios = _gestor.ObtenerTurnosPrioritarios();
        ActualizarListadoTurnos(prioritarios);
        _statusLabel.Text = $"Mostrando turnos prioritarios ({prioritarios.Length}).";
        RegistrarEnHistorialEventos($"[UI: Click] Filtro de turnos prioritarios -> {prioritarios.Length} turno(s).");
    }

    private void BtnReporteMatricial_Click(object? sender, EventArgs e)
    {
        bool[,] matriz = _gestor.ObtenerMatrizDisponibilidad();
        StringBuilder sb = new();
        sb.AppendLine("REPORTE MATRICIAL DE DISPONIBILIDAD (TURNOS CADA 30 MINUTOS)");
        sb.AppendLine(new string('-', 66));

        for (int fila = 0; fila < matriz.GetLength(0); fila++)
        {
            int libresDia = 0;
            for (int col = 0; col < matriz.GetLength(1); col++)
            {
                if (matriz[fila, col])
                {
                    libresDia++;
                }
            }

            sb.AppendLine($"{GestorClinica.DiasSemana[fila],-10}: {libresDia} cupos libres / {matriz.GetLength(1) - libresDia} ocupados");
        }

        int disponibles = _gestor.ContarCuposDisponibles();
        sb.AppendLine(new string('-', 66));
        sb.AppendLine($"Total disponibles: {disponibles} | Total ocupados: {_gestor.CapacidadMaxima - disponibles} | Capacidad: {_gestor.CapacidadMaxima}");

        RegistrarEnHistorialEventos("[UI: Click] Reporte matricial generado.");
        MessageBox.Show(sb.ToString(), "Reporte Matricial", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    private void Jornada_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton rb && !rb.Checked)
        {
            return;
        }

        if (_rbManana.Checked && !GestorClinica.EsHorarioManana(_cmbHorario.SelectedIndex))
        {
            _cmbHorario.SelectedIndex = 0;
        }
        else if (_rbTarde.Checked && GestorClinica.EsHorarioManana(_cmbHorario.SelectedIndex))
        {
            _cmbHorario.SelectedIndex = GestorClinica.IndiceInicioTarde;
        }

        char jornada = _rbManana.Checked ? 'M' : 'T';
        RegistrarEnHistorialEventos($"[UI: CheckedChanged] Jornada seleccionada: {jornada}.");
    }

    private void HorarioODia_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ActualizarEstadoEspacioSeleccionado();
    }

    private void TxtBusqueda_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            BtnConsultar_Click(sender, EventArgs.Empty);
        }
    }

    private void DgvMatriz_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex <= 0)
        {
            return;
        }

        int indiceDia = e.RowIndex;
        int indiceHorario = e.ColumnIndex - 1;

        try
        {
            (string dia, string horario) = _gestor.ObtenerEtiquetaTurno(indiceDia, indiceHorario);

            if (_gestor.EstaDisponible(indiceDia, indiceHorario))
            {
                if (!EsAdministrador)
                {
                    _statusLabel.Text = $"Espacio {dia} ({horario}) disponible. Solo el Administrador puede registrar turnos.";
                    return;
                }

                if (GestorClinica.EsHorarioManana(indiceHorario))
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

                _statusLabel.Text = $"Espacio seleccionado desde la matriz: {dia} ({horario}).";
                RegistrarEnHistorialEventos($"[UI: CellDoubleClick] Espacio disponible seleccionado -> {dia} {horario}");
            }
            else
            {
                TurnoPaciente? ocupado = _gestor.ObtenerTurnoEnEspacio(indiceDia, indiceHorario);
                string detalle = ocupado is not null
                    ? ocupado.FormatearResumen(dia, horario)
                    : $"El espacio {dia} ({horario}) está ocupado.";

                RegistrarEnHistorialEventos($"[UI: CellDoubleClick] Consulta de espacio ocupado -> {dia} {horario}");
                MessageBox.Show(detalle, "Turno Ocupado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (IndexOutOfRangeException)
        {
            MessageBox.Show("La celda seleccionada está fuera de los límites de la matriz.", "Índice fuera de rango", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FormPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (CerrarSesionSolicitado)
        {
            return;
        }

        DialogResult confirmacion = MessageBox.Show(
            "¿Desea salir del sistema y volver a la ventana de inicio de sesión?",
            "Salir del sistema",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmacion == DialogResult.No)
        {
            e.Cancel = true;
            return;
        }

        CerrarSesionSolicitado = true;
    }

    // =========================================================
    // Métodos auxiliares de actualización visual
    // =========================================================

    private void ActualizarListadoTurnos(TurnoPaciente[] turnos)
    {
        _dgvTurnos.Rows.Clear();
        decimal totalRecaudado = 0m;
        int totalPrioritarios = 0;

        for (int i = 0; i < turnos.Length; i++)
        {
            TurnoPaciente t = turnos[i];
            (string dia, string horario) = _gestor.ObtenerEtiquetaTurno(t.IndiceDia, t.IndiceHorario);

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

            totalRecaudado += t.ValorConsulta;
            if (t.EsPrioritario)
            {
                totalPrioritarios++;
            }
        }

        string textoBase =
            $"Mostrando: {turnos.Length} turno(s) | Total registrados: {_gestor.CantidadTurnos}/{_gestor.CapacidadMaxima} | " +
            $"Prioritarios: {totalPrioritarios}";

        _lblResumenTurnos.Text = EsAdministrador
            ? $"{textoBase} | Recaudación: ${totalRecaudado:F2}"
            : textoBase;
    }

    private void ActualizarMatrizDisponibilidad()
    {
        _dgvMatriz.Rows.Clear();
        bool[,] matriz = _gestor.ObtenerMatrizDisponibilidad();

        for (int fila = 0; fila < matriz.GetLength(0); fila++)
        {
            int rowIndex = _dgvMatriz.Rows.Add();
            DataGridViewRow row = _dgvMatriz.Rows[rowIndex];
            row.Cells[0].Value = GestorClinica.DiasSemana[fila];
            row.Cells[0].Style.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            row.Cells[0].Style.BackColor = Color.FromArgb(240, 243, 248);

            for (int col = 0; col < matriz.GetLength(1); col++)
            {
                bool libre = matriz[fila, col];
                DataGridViewCell cell = row.Cells[col + 1];
                cell.Value = libre ? "Disponible" : "Ocupado";
                cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                cell.Style.BackColor = libre ? Color.FromArgb(220, 245, 226) : Color.FromArgb(252, 224, 224);
                cell.Style.ForeColor = libre ? Color.FromArgb(20, 90, 40) : Color.FromArgb(145, 28, 28);
            }
        }

        int disponibles = _gestor.ContarCuposDisponibles();
        int ocupados = _gestor.CapacidadMaxima - disponibles;
        _lblResumenMatriz.Text = $"Disponibles: {disponibles} | Ocupados: {ocupados} | Total: {_gestor.CapacidadMaxima}";
    }

    private void ActualizarEstadoEspacioSeleccionado()
    {
        if (!EsAdministrador || _cmbDia.SelectedIndex < 0 || _cmbHorario.SelectedIndex < 0)
        {
            return;
        }

        try
        {
            bool disponible = _gestor.EstaDisponible(_cmbDia.SelectedIndex, _cmbHorario.SelectedIndex);
            _lblEstadoEspacio.Text = disponible ? "Disponible" : "Ocupado";
            _lblEstadoEspacio.ForeColor = disponible ? Color.FromArgb(20, 120, 50) : Color.FromArgb(180, 30, 30);
        }
        catch (IndexOutOfRangeException)
        {
            _lblEstadoEspacio.Text = "Fuera de rango";
            _lblEstadoEspacio.ForeColor = Color.DarkOrange;
        }
    }

    private void LimpiarFormularioRegistro()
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

    private void RegistrarEnHistorialEventos(string mensaje)
    {
        string linea = $"[{DateTime.Now:HH:mm:ss}] {mensaje}";
        _lstEventos.Items.Insert(0, linea);
    }

    private static Label CrearEtiqueta(string texto)
    {
        return new Label
        {
            Text = texto,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 6, 6)
        };
    }

    private static void AgregarFilaCampo(TableLayoutPanel tabla, int fila, string etiqueta, Control control)
    {
        tabla.Controls.Add(CrearEtiqueta(etiqueta), 0, fila);
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(3, 4, 3, 4);
        tabla.Controls.Add(control, 1, fila);
    }

    private static void EstilizarBoton(Button boton, Color fondo, Color texto, int ancho)
    {
        boton.BackColor = fondo;
        boton.ForeColor = texto;
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        boton.Width = ancho;
        boton.Height = 32;
        boton.Cursor = Cursors.Hand;
        boton.Margin = new Padding(0, 0, 8, 6);
    }
}
