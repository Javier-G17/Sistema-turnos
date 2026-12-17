using TurnosApp.Domain.Entities;

namespace TurnosApp.Domain.Interfaces;

/// <summary>
/// Contrato de persistencia para cargar y guardar los turnos médicos.
/// </summary>
public interface IRepositorioTurnos
{
    TurnoPaciente[] Cargar();
    void Guardar(TurnoPaciente[] turnos);
}
