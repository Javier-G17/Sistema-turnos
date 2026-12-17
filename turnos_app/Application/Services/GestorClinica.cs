using System.Globalization;
using TurnosApp.Domain.Catalogos;
using TurnosApp.Domain.Entities;
using TurnosApp.Domain.Enums;
using TurnosApp.Domain.Events;
using TurnosApp.Domain.Interfaces;

namespace TurnosApp.Application.Services;

/// <summary>
/// Servicio de dominio/aplicación que administra las estructuras estáticas
/// (vector de turnos y matriz de disponibilidad), reglas de negocio y eventos.
/// </summary>
public class GestorClinica : IGestorClinica
{
    private readonly TurnoPaciente[] _turnos;
    private readonly bool[,] _disponibilidad;
    private readonly IRepositorioTurnos _repositorio;
    private int _cantidadTurnos;

    public event EventHandler<TurnoRegistradoEventArgs>? TurnoRegistrado;
    public event EventHandler<TurnoEliminadoEventArgs>? TurnoEliminado;
    public event EventHandler<DisponibilidadActualizadaEventArgs>? DisponibilidadActualizada;

    public GestorClinica(IRepositorioTurnos repositorio)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));

        int totalDias = CatalogoClinica.DiasSemana.Length;
        int totalHorarios = CatalogoClinica.HorariosAtencion.Length;

        _turnos = new TurnoPaciente[totalDias * totalHorarios];
        _disponibilidad = new bool[totalDias, totalHorarios];
        _cantidadTurnos = 0;

        InicializarDisponibilidad();
        CargarTurnosIniciales();
    }

    public int CapacidadMaxima => _turnos.Length;
    public int CantidadTurnos => _cantidadTurnos;

    public bool EstaDisponible(int indiceDia, int indiceHorario)
    {
        return _disponibilidad[indiceDia, indiceHorario];
    }

    public (string Dia, string Horario) ObtenerEtiquetaTurno(int indiceDia, int indiceHorario)
    {
        return CatalogoClinica.ObtenerEtiquetaTurno(indiceDia, indiceHorario);
    }

    public TurnoPaciente? ObtenerTurnoEnEspacio(int indiceDia, int indiceHorario)
    {
        for (int i = 0; i < _cantidadTurnos; i++)
        {
            if (_turnos[i].IndiceDia == indiceDia && _turnos[i].IndiceHorario == indiceHorario)
            {
                return _turnos[i];
            }
        }

        return null;
    }

    public void RegistrarTurno(TurnoPaciente nuevoTurno)
    {
        ArgumentNullException.ThrowIfNull(nuevoTurno);

        if (_cantidadTurnos >= _turnos.Length)
        {
            throw new InvalidOperationException("No existen cupos disponibles: el arreglo de turnos está lleno.");
        }

        if (!_disponibilidad[nuevoTurno.IndiceDia, nuevoTurno.IndiceHorario])
        {
            (string diaOcupado, string horarioOcupado) = ObtenerEtiquetaTurno(nuevoTurno.IndiceDia, nuevoTurno.IndiceHorario);
            throw new InvalidOperationException($"El turno para {diaOcupado} en el horario {horarioOcupado} ya se encuentra ocupado.");
        }

        if (!CatalogoClinica.JornadaCorrespondeAHorario(nuevoTurno.Jornada, nuevoTurno.IndiceHorario))
        {
            throw new ArgumentException("El horario seleccionado no corresponde a la jornada ingresada ('M' para mañana, 'T' para tarde).");
        }

        if (ExisteTurnoEnHorarioParaCedula(nuevoTurno.Cedula, nuevoTurno.IndiceDia, nuevoTurno.IndiceHorario))
        {
            throw new InvalidOperationException("El paciente ya tiene un turno registrado en ese día y horario.");
        }

        _turnos[_cantidadTurnos] = nuevoTurno;
        _cantidadTurnos++;
        _disponibilidad[nuevoTurno.IndiceDia, nuevoTurno.IndiceHorario] = false;

        PersistirEstadoActual();

        (string dia, string horario) = ObtenerEtiquetaTurno(nuevoTurno.IndiceDia, nuevoTurno.IndiceHorario);
        TurnoRegistrado?.Invoke(this, new TurnoRegistradoEventArgs(nuevoTurno, dia, horario, _cantidadTurnos, _turnos.Length));
        NotificarDisponibilidadActualizada();
    }

    public void EliminarTurno(string cedula, int indiceDia, int indiceHorario)
    {
        int indiceEncontrado = BuscarIndiceTurno(cedula, indiceDia, indiceHorario);
        if (indiceEncontrado == -1)
        {
            throw new InvalidOperationException("No se encontró el turno seleccionado para eliminar.");
        }

        TurnoPaciente turnoEliminado = _turnos[indiceEncontrado];

        for (int i = indiceEncontrado; i < _cantidadTurnos - 1; i++)
        {
            _turnos[i] = _turnos[i + 1];
        }

        _cantidadTurnos--;
        _turnos[_cantidadTurnos] = null!;
        _disponibilidad[indiceDia, indiceHorario] = true;

        PersistirEstadoActual();

        (string dia, string horario) = ObtenerEtiquetaTurno(indiceDia, indiceHorario);
        TurnoEliminado?.Invoke(this, new TurnoEliminadoEventArgs(turnoEliminado, dia, horario, _cantidadTurnos, _turnos.Length));
        NotificarDisponibilidadActualizada();
    }

    public TurnoPaciente[] ObtenerTodosLosTurnos()
    {
        TurnoPaciente[] resultado = new TurnoPaciente[_cantidadTurnos];
        for (int i = 0; i < _cantidadTurnos; i++)
        {
            resultado[i] = _turnos[i];
        }

        return resultado;
    }

    public TurnoPaciente[] ObtenerTurnosPrioritarios()
    {
        return FiltrarTurnos(turno => turno.EsPrioritario);
    }

    public TurnoPaciente[] ConsultarTurnos(CriterioBusqueda criterio, string valorBusqueda)
    {
        if (string.IsNullOrWhiteSpace(valorBusqueda))
        {
            throw new ArgumentException("El criterio de búsqueda no puede estar vacío.");
        }

        string filtro = valorBusqueda.Trim();
        CompareInfo comparador = CultureInfo.CurrentCulture.CompareInfo;

        return criterio switch
        {
            CriterioBusqueda.Cedula => FiltrarTurnos(t =>
                t.Cedula.Equals(filtro, StringComparison.OrdinalIgnoreCase)),
            CriterioBusqueda.Especialidad => FiltrarTurnos(t =>
                comparador.IndexOf(t.Especialidad, filtro, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0),
            _ => throw new ArgumentException("Criterio de consulta no válido.")
        };
    }

    public bool[,] ObtenerMatrizDisponibilidad()
    {
        int filas = _disponibilidad.GetLength(0);
        int columnas = _disponibilidad.GetLength(1);
        bool[,] copia = new bool[filas, columnas];

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                copia[i, j] = _disponibilidad[i, j];
            }
        }

        return copia;
    }

    public int ContarCuposDisponibles()
    {
        int disponibles = 0;
        for (int i = 0; i < _disponibilidad.GetLength(0); i++)
        {
            for (int j = 0; j < _disponibilidad.GetLength(1); j++)
            {
                if (_disponibilidad[i, j])
                {
                    disponibles++;
                }
            }
        }

        return disponibles;
    }

    private void InicializarDisponibilidad()
    {
        for (int fila = 0; fila < _disponibilidad.GetLength(0); fila++)
        {
            for (int columna = 0; columna < _disponibilidad.GetLength(1); columna++)
            {
                _disponibilidad[fila, columna] = true;
            }
        }
    }

    private void CargarTurnosIniciales()
    {
        TurnoPaciente[] cargados = _repositorio.Cargar();

        for (int i = 0; i < cargados.Length && _cantidadTurnos < _turnos.Length; i++)
        {
            TurnoPaciente turno = cargados[i];
            if (!IndicesValidosYDisponibles(turno.IndiceDia, turno.IndiceHorario))
            {
                continue;
            }

            _turnos[_cantidadTurnos] = turno;
            _cantidadTurnos++;
            _disponibilidad[turno.IndiceDia, turno.IndiceHorario] = false;
        }
    }

    private bool IndicesValidosYDisponibles(int indiceDia, int indiceHorario)
    {
        return indiceDia >= 0 && indiceDia < CatalogoClinica.DiasSemana.Length &&
               indiceHorario >= 0 && indiceHorario < CatalogoClinica.HorariosAtencion.Length &&
               _disponibilidad[indiceDia, indiceHorario];
    }

    private void PersistirEstadoActual()
    {
        _repositorio.Guardar(ObtenerTodosLosTurnos());
    }

    private void NotificarDisponibilidadActualizada()
    {
        int disponibles = ContarCuposDisponibles();
        DisponibilidadActualizada?.Invoke(this, new DisponibilidadActualizadaEventArgs(disponibles, _turnos.Length - disponibles));
    }

    private int BuscarIndiceTurno(string cedula, int indiceDia, int indiceHorario)
    {
        for (int i = 0; i < _cantidadTurnos; i++)
        {
            if (_turnos[i].Cedula.Equals(cedula, StringComparison.OrdinalIgnoreCase) &&
                _turnos[i].IndiceDia == indiceDia &&
                _turnos[i].IndiceHorario == indiceHorario)
            {
                return i;
            }
        }

        return -1;
    }

    private bool ExisteTurnoEnHorarioParaCedula(string cedula, int indiceDia, int indiceHorario)
    {
        return BuscarIndiceTurno(cedula, indiceDia, indiceHorario) != -1;
    }

    private TurnoPaciente[] FiltrarTurnos(Func<TurnoPaciente, bool> predicado)
    {
        TurnoPaciente[] temporales = new TurnoPaciente[_cantidadTurnos];
        int contador = 0;

        for (int i = 0; i < _cantidadTurnos; i++)
        {
            if (predicado(_turnos[i]))
            {
                temporales[contador] = _turnos[i];
                contador++;
            }
        }

        TurnoPaciente[] resultado = new TurnoPaciente[contador];
        for (int i = 0; i < contador; i++)
        {
            resultado[i] = temporales[i];
        }

        return resultado;
    }
}
