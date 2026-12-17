using TurnosApp.Domain.Entities;

namespace TurnosApp.Domain.Events;

/// <summary>
/// Argumentos base para eventos relacionados con un turno médico.
/// </summary>
public abstract class TurnoEventArgs : EventArgs
{
    protected TurnoEventArgs(TurnoPaciente turno, string dia, string horario, int totalTurnos, int capacidadMaxima)
    {
        Turno = turno;
        Dia = dia;
        Horario = horario;
        TotalTurnos = totalTurnos;
        CapacidadMaxima = capacidadMaxima;
    }

    public TurnoPaciente Turno { get; }
    public string Dia { get; }
    public string Horario { get; }
    public int TotalTurnos { get; }
    public int CapacidadMaxima { get; }
}

/// <summary>
/// Argumentos del evento disparado cuando se registra un nuevo turno médico.
/// </summary>
public sealed class TurnoRegistradoEventArgs : TurnoEventArgs
{
    public TurnoRegistradoEventArgs(TurnoPaciente turno, string dia, string horario, int totalTurnos, int capacidadMaxima)
        : base(turno, dia, horario, totalTurnos, capacidadMaxima)
    {
    }
}

/// <summary>
/// Argumentos del evento disparado cuando se elimina un turno médico.
/// </summary>
public sealed class TurnoEliminadoEventArgs : TurnoEventArgs
{
    public TurnoEliminadoEventArgs(TurnoPaciente turno, string dia, string horario, int totalTurnos, int capacidadMaxima)
        : base(turno, dia, horario, totalTurnos, capacidadMaxima)
    {
    }
}

/// <summary>
/// Argumentos del evento disparado cuando cambia la matriz de disponibilidad.
/// </summary>
public sealed class DisponibilidadActualizadaEventArgs : EventArgs
{
    public DisponibilidadActualizadaEventArgs(int cuposDisponibles, int cuposOcupados)
    {
        CuposDisponibles = cuposDisponibles;
        CuposOcupados = cuposOcupados;
    }

    public int CuposDisponibles { get; }
    public int CuposOcupados { get; }
}
