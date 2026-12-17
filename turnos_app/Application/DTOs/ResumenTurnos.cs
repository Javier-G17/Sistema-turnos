namespace TurnosApp.Application.DTOs;

/// <summary>
/// Resumen estadístico y financiero de un conjunto de turnos mostrados.
/// </summary>
public readonly record struct ResumenTurnos(
    int Mostrados,
    int TotalRegistrados,
    int CapacidadMaxima,
    int Prioritarios,
    decimal TotalRecaudado);
