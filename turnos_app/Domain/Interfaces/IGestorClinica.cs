using TurnosApp.Domain.Entities;
using TurnosApp.Domain.Enums;
using TurnosApp.Domain.Events;

namespace TurnosApp.Domain.Interfaces;

/// <summary>
/// Contrato principal del gestor de turnos y disponibilidad de la clínica.
/// </summary>
public interface IGestorClinica
{
    int CapacidadMaxima { get; }
    int CantidadTurnos { get; }

    event EventHandler<TurnoRegistradoEventArgs>? TurnoRegistrado;
    event EventHandler<TurnoEliminadoEventArgs>? TurnoEliminado;
    event EventHandler<DisponibilidadActualizadaEventArgs>? DisponibilidadActualizada;

    bool EstaDisponible(int indiceDia, int indiceHorario);
    (string Dia, string Horario) ObtenerEtiquetaTurno(int indiceDia, int indiceHorario);
    TurnoPaciente? ObtenerTurnoEnEspacio(int indiceDia, int indiceHorario);
    void RegistrarTurno(TurnoPaciente nuevoTurno);
    void EliminarTurno(string cedula, int indiceDia, int indiceHorario);
    TurnoPaciente[] ObtenerTodosLosTurnos();
    TurnoPaciente[] ObtenerTurnosPrioritarios();
    TurnoPaciente[] ConsultarTurnos(CriterioBusqueda criterio, string valorBusqueda);
    bool[,] ObtenerMatrizDisponibilidad();
    int ContarCuposDisponibles();
}
