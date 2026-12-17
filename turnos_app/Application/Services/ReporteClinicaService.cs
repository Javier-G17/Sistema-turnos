using System.Text;
using TurnosApp.Application.DTOs;
using TurnosApp.Domain.Catalogos;
using TurnosApp.Domain.Entities;
using TurnosApp.Domain.Interfaces;

namespace TurnosApp.Application.Services;

/// <summary>
/// Servicio encargado de calcular resúmenes y generar reportes de agenda y disponibilidad.
/// </summary>
public sealed class ReporteClinicaService
{
    public ResumenTurnos CalcularResumen(TurnoPaciente[] turnos, int totalRegistrados, int capacidadMaxima)
    {
        decimal totalRecaudado = 0m;
        int totalPrioritarios = 0;

        for (int i = 0; i < turnos.Length; i++)
        {
            totalRecaudado += turnos[i].ValorConsulta;
            if (turnos[i].EsPrioritario)
            {
                totalPrioritarios++;
            }
        }

        return new ResumenTurnos(
            turnos.Length,
            totalRegistrados,
            capacidadMaxima,
            totalPrioritarios,
            totalRecaudado);
    }

    public string GenerarReporteMatricial(IGestorClinica gestor)
    {
        ArgumentNullException.ThrowIfNull(gestor);

        bool[,] matriz = gestor.ObtenerMatrizDisponibilidad();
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

            sb.AppendLine($"{CatalogoClinica.DiasSemana[fila],-10}: {libresDia} cupos libres / {matriz.GetLength(1) - libresDia} ocupados");
        }

        int disponibles = gestor.ContarCuposDisponibles();
        sb.AppendLine(new string('-', 66));
        sb.AppendLine($"Total disponibles: {disponibles} | Total ocupados: {gestor.CapacidadMaxima - disponibles} | Capacidad: {gestor.CapacidadMaxima}");

        return sb.ToString();
    }
}
