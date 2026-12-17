using TurnosApp.Application.DTOs;
using TurnosApp.Application.Services;
using TurnosApp.Domain.Entities;
using TurnosApp.Domain.Enums;
using TurnosApp.Domain.Events;
using TurnosApp.Domain.Interfaces;
using TurnosApp.Presentation.Controls;
using TurnosApp.Presentation.Helpers;

namespace TurnosApp.Presentation.Forms;

/// <summary>
/// Ventana principal de la aplicación. Orquesta los paneles modulares y traduce
/// las acciones del usuario hacia los servicios de aplicación y dominio.
/// </summary>
public class FormPrincipal : Form
{
    private readonly IGestorClinica _gestor;
    private readonly UsuarioSistema _usuarioActual;
    private readonly ReporteClinicaService _reporteService;

    private readonly Button _btnCerrarSesion = new() { Text = "Cerrar Sesión" };
    private readonly StatusStrip _statusStrip = new();
    private readonly ToolStripStatusLabel _statusLabel = new();

    private PanelRegistroAdminControl? _panelAdmin;
    private PanelPersonalMedicoControl? _panelMedico;
    private TabTurnosControl _tabTurnos = null!;
    private TabMatrizControl _tabMatriz = null!;
    private TabEventosControl _tabEventos = null!;

    public bool CerrarSesionSolicitado { get; private set; }

    public FormPrincipal(
        IGestorClinica gestor,
        UsuarioSistema usuarioActual,
        ReporteClinicaService reporteService)
    {
        _gestor = gestor ?? throw new ArgumentNullException(nameof(gestor));
        _usuarioActual = usuarioActual ?? throw new ArgumentNullException(nameof(usuarioActual));
        _reporteService = reporteService ?? throw new ArgumentNullException(nameof(reporteService));

        ConfigurarFormulario();
        ConstruirInterfaz();
        SuscribirEventos();
        CargarEstadoInicial();
    }

    private bool EsAdministrador => _usuarioActual.Rol == RolUsuario.Administrador;

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        // Desuscribir eventos de dominio para evitar referencias retenidas entre sesiones.
        _gestor.TurnoRegistrado -= Gestor_TurnoRegistrado;
        _gestor.TurnoEliminado -= Gestor_TurnoEliminado;
        _gestor.DisponibilidadActualizada -= Gestor_DisponibilidadActualizada;
        base.OnFormClosed(e);
    }

    private void ConfigurarFormulario()
    {
        Text = $"Sistema de Gestión de Turnos Médicos - {_usuarioActual.NombreRol}";
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        Size = new Size(1220, 740);
        MinimumSize = new Size(1020, 650);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        BackColor = UiStyles.ColorFondoApp;
    }

    private void ConstruirInterfaz()
    {
        Panel panelHeader = ConstruirEncabezado();

        _statusLabel.Text = $"Sesión iniciada como {_usuarioActual.NombreRol}. {_gestor.ContarCuposDisponibles()} cupos disponibles.";
        _statusStrip.Items.Add(_statusLabel);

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

        Control panelIzquierdo;
        if (EsAdministrador)
        {
            _panelAdmin = new PanelRegistroAdminControl();
            panelIzquierdo = _panelAdmin;
        }
        else
        {
            _panelMedico = new PanelPersonalMedicoControl();
            panelIzquierdo = _panelMedico;
        }

        TabControl tabPrincipal = ConstruirPanelDerecho();

        layoutPrincipal.Controls.Add(panelIzquierdo, 0, 0);
        layoutPrincipal.Controls.Add(tabPrincipal, 1, 0);

        Controls.Add(layoutPrincipal);
        Controls.Add(panelHeader);
        Controls.Add(_statusStrip);
    }

    private Panel ConstruirEncabezado()
    {
        Panel panelHeader = new()
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = UiStyles.ColorEncabezado,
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
            ForeColor = UiStyles.ColorSubtituloEncabezado,
            Font = new Font("Segoe UI", 9f),
            AutoSize = true,
            Dock = DockStyle.Bottom
        };

        pnlTitulos.Controls.Add(lblSubtitulo);
        pnlTitulos.Controls.Add(lblTitulo);

        UiStyles.EstilizarBoton(_btnCerrarSesion, UiStyles.ColorAdvertencia, Color.Black, 125, 32, new Padding(12, 6, 0, 0));

        headerLayout.Controls.Add(pnlTitulos, 0, 0);
        headerLayout.Controls.Add(_btnCerrarSesion, 1, 0);
        panelHeader.Controls.Add(headerLayout);

        return panelHeader;
    }

    private TabControl ConstruirPanelDerecho()
    {
        TabControl tabs = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Point(10, 6)
        };

        _tabTurnos = new TabTurnosControl(EsAdministrador);
        _tabMatriz = new TabMatrizControl(EsAdministrador);
        _tabEventos = new TabEventosControl();

        TabPage tpTurnos = new("Turnos y Consultas") { BackColor = Color.White, Padding = new Padding(10) };
        TabPage tpMatriz = new("Matriz de Disponibilidad (30 min)") { BackColor = Color.White, Padding = new Padding(10) };
        TabPage tpEventos = new("Registro de Eventos") { BackColor = Color.White, Padding = new Padding(10) };

        tpTurnos.Controls.Add(_tabTurnos);
        tpMatriz.Controls.Add(_tabMatriz);
        tpEventos.Controls.Add(_tabEventos);

        tabs.TabPages.Add(tpTurnos);
        tabs.TabPages.Add(tpMatriz);
        tabs.TabPages.Add(tpEventos);

        return tabs;
    }

    private void SuscribirEventos()
    {
        _gestor.TurnoRegistrado += Gestor_TurnoRegistrado;
        _gestor.TurnoEliminado += Gestor_TurnoEliminado;
        _gestor.DisponibilidadActualizada += Gestor_DisponibilidadActualizada;

        _btnCerrarSesion.Click += BtnCerrarSesion_Click;
        FormClosing += FormPrincipal_FormClosing;

        _tabTurnos.ConsultarSolicitado += TabTurnos_ConsultarSolicitado;
        _tabTurnos.VerTodosSolicitado += (_, _) => MostrarTodosLosTurnos();
        _tabTurnos.EliminarSolicitado += TabTurnos_EliminarSolicitado;

        _tabMatriz.CeldaDobleClic += TabMatriz_CeldaDobleClic;
        _tabMatriz.ReporteMatricialSolicitado += (_, _) => MostrarReporteMatricial();

        if (_panelAdmin is not null)
        {
            _panelAdmin.RegistrarSolicitado += PanelAdmin_RegistrarSolicitado;
            _panelAdmin.LimpiarEjecutado += (_, _) =>
            {
                _statusLabel.Text = "Formulario de registro limpiado.";
                _tabEventos.RegistrarEvento("[UI: Click] Botón Limpiar ejecutado.");
            };
            _panelAdmin.SalirSolicitado += (_, _) => Close();
            _panelAdmin.JornadaCambiada += (_, jornada) =>
                _tabEventos.RegistrarEvento($"[UI: CheckedChanged] Jornada seleccionada: {jornada}.");
            _panelAdmin.EspacioSeleccionadoCambiado += (_, _) => ActualizarEstadoEspacioSeleccionado();
        }

        if (_panelMedico is not null)
        {
            _panelMedico.VerAgendaCompletaSolicitada += (_, _) =>
            {
                _tabTurnos.LimpiarBusqueda();
                MostrarTodosLosTurnos();
            };
            _panelMedico.FiltrarPrioritariosSolicitado += (_, _) => MostrarTurnosPrioritarios();
            _panelMedico.ReporteMatricialSolicitado += (_, _) => MostrarReporteMatricial();
            _panelMedico.SalirSolicitado += (_, _) => Close();
        }
    }

    private void CargarEstadoInicial()
    {
        ActualizarEstadoEspacioSeleccionado();
        ActualizarListadoTurnos(_gestor.ObtenerTodosLosTurnos());
        ActualizarMatrizDisponibilidad();
        _tabEventos.RegistrarEvento($"[Sesión] Ingreso como {_usuarioActual.NombreRol} ({_usuarioActual.NombreUsuario}).");
    }

    private void Gestor_TurnoRegistrado(object? sender, TurnoRegistradoEventArgs e)
    {
        ActualizarListadoTurnos(_gestor.ObtenerTodosLosTurnos());
        _statusLabel.Text = $"Turno registrado: {e.Turno.NombreCompleto} ({e.Dia} {e.Horario}). Total: {e.TotalTurnos}/{e.CapacidadMaxima}.";
        _tabEventos.RegistrarEvento($"[Dominio: TurnoRegistrado] {e.Turno.Cedula} - {e.Turno.NombreCompleto} ({e.Turno.Especialidad}) | {e.Dia} {e.Horario}");
    }

    private void Gestor_TurnoEliminado(object? sender, TurnoEliminadoEventArgs e)
    {
        ActualizarListadoTurnos(_gestor.ObtenerTodosLosTurnos());
        _statusLabel.Text = $"Turno eliminado: {e.Turno.NombreCompleto} ({e.Dia} {e.Horario}). Total: {e.TotalTurnos}/{e.CapacidadMaxima}.";
        _tabEventos.RegistrarEvento($"[Dominio: TurnoEliminado] {e.Turno.Cedula} - {e.Turno.NombreCompleto} | {e.Dia} {e.Horario}");
    }

    private void Gestor_DisponibilidadActualizada(object? sender, DisponibilidadActualizadaEventArgs e)
    {
        ActualizarMatrizDisponibilidad();
        ActualizarEstadoEspacioSeleccionado();
        _tabEventos.RegistrarEvento($"[Dominio: DisponibilidadActualizada] Libres: {e.CuposDisponibles} | Ocupados: {e.CuposOcupados}");
    }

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

    private void PanelAdmin_RegistrarSolicitado(object? sender, EventArgs e)
    {
        if (_panelAdmin is null)
        {
            return;
        }

        try
        {
            int indiceDia = _panelAdmin.IndiceDiaSeleccionado;
            int indiceHorario = _panelAdmin.IndiceHorarioSeleccionado;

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

            TurnoPaciente nuevoTurno = _panelAdmin.ConstruirTurnoDesdeFormulario();
            _gestor.RegistrarTurno(nuevoTurno);

            MessageBox.Show(
                $"Turno registrado correctamente para {nuevoTurno.NombreCompleto}.",
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _panelAdmin.LimpiarFormulario();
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

    private void TabTurnos_ConsultarSolicitado(object? sender, (CriterioBusqueda Criterio, string Valor) consulta)
    {
        try
        {
            TurnoPaciente[] resultados = _gestor.ConsultarTurnos(consulta.Criterio, consulta.Valor);
            ActualizarListadoTurnos(resultados);

            string tipo = consulta.Criterio == CriterioBusqueda.Cedula ? "cédula" : "especialidad";
            _statusLabel.Text = $"Consulta por {tipo}: {resultados.Length} coincidencia(s) encontrada(s).";
            _tabEventos.RegistrarEvento($"[UI: Click] Consulta por {tipo} ('{consulta.Valor.Trim()}') -> {resultados.Length} resultado(s).");
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Consulta de turnos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void TabTurnos_EliminarSolicitado(object? sender, TurnoPaciente? seleccionado)
    {
        if (seleccionado is null)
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

    private void TabMatriz_CeldaDobleClic(object? sender, (int IndiceDia, int IndiceHorario) celda)
    {
        try
        {
            (string dia, string horario) = _gestor.ObtenerEtiquetaTurno(celda.IndiceDia, celda.IndiceHorario);

            if (_gestor.EstaDisponible(celda.IndiceDia, celda.IndiceHorario))
            {
                if (!EsAdministrador || _panelAdmin is null)
                {
                    _statusLabel.Text = $"Espacio {dia} ({horario}) disponible. Solo el Administrador puede registrar turnos.";
                    return;
                }

                _panelAdmin.SeleccionarEspacioDesdeMatriz(celda.IndiceDia, celda.IndiceHorario);
                _statusLabel.Text = $"Espacio seleccionado desde la matriz: {dia} ({horario}).";
                _tabEventos.RegistrarEvento($"[UI: CellDoubleClick] Espacio disponible seleccionado -> {dia} {horario}");
            }
            else
            {
                TurnoPaciente? ocupado = _gestor.ObtenerTurnoEnEspacio(celda.IndiceDia, celda.IndiceHorario);
                string detalle = ocupado is not null
                    ? ocupado.FormatearResumen(dia, horario)
                    : $"El espacio {dia} ({horario}) está ocupado.";

                _tabEventos.RegistrarEvento($"[UI: CellDoubleClick] Consulta de espacio ocupado -> {dia} {horario}");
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

    private void MostrarTodosLosTurnos()
    {
        TurnoPaciente[] todos = _gestor.ObtenerTodosLosTurnos();
        ActualizarListadoTurnos(todos);
        _statusLabel.Text = $"Mostrando todos los turnos registrados ({todos.Length}).";
        _tabEventos.RegistrarEvento($"[UI: Click] Visualización completa ({todos.Length} turnos).");
    }

    private void MostrarTurnosPrioritarios()
    {
        TurnoPaciente[] prioritarios = _gestor.ObtenerTurnosPrioritarios();
        ActualizarListadoTurnos(prioritarios);
        _statusLabel.Text = $"Mostrando turnos prioritarios ({prioritarios.Length}).";
        _tabEventos.RegistrarEvento($"[UI: Click] Filtro de turnos prioritarios -> {prioritarios.Length} turno(s).");
    }

    private void MostrarReporteMatricial()
    {
        string reporte = _reporteService.GenerarReporteMatricial(_gestor);
        _tabEventos.RegistrarEvento("[UI: Click] Reporte matricial generado.");
        MessageBox.Show(reporte, "Reporte Matricial", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ActualizarListadoTurnos(TurnoPaciente[] turnos)
    {
        ResumenTurnos resumen = _reporteService.CalcularResumen(turnos, _gestor.CantidadTurnos, _gestor.CapacidadMaxima);
        _tabTurnos.MostrarTurnos(turnos, resumen, EsAdministrador);
    }

    private void ActualizarMatrizDisponibilidad()
    {
        _tabMatriz.ActualizarMatriz(
            _gestor.ObtenerMatrizDisponibilidad(),
            _gestor.ContarCuposDisponibles(),
            _gestor.CapacidadMaxima);
    }

    private void ActualizarEstadoEspacioSeleccionado()
    {
        if (_panelAdmin is null || _panelAdmin.IndiceDiaSeleccionado < 0 || _panelAdmin.IndiceHorarioSeleccionado < 0)
        {
            return;
        }

        try
        {
            bool disponible = _gestor.EstaDisponible(_panelAdmin.IndiceDiaSeleccionado, _panelAdmin.IndiceHorarioSeleccionado);
            _panelAdmin.ActualizarEstadoEspacio(disponible);
        }
        catch (IndexOutOfRangeException)
        {
            _panelAdmin.MostrarEspacioFueraDeRango();
        }
    }
}
