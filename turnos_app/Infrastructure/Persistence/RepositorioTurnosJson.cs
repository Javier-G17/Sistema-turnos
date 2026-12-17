using System.Text.Json;
using TurnosApp.Domain.Entities;
using TurnosApp.Domain.Interfaces;

namespace TurnosApp.Infrastructure.Persistence;

/// <summary>
/// Implementación de persistencia de turnos utilizando un archivo JSON local.
/// </summary>
public sealed class RepositorioTurnosJson : IRepositorioTurnos
{
    private static readonly JsonSerializerOptions OpcionesJson = new()
    {
        WriteIndented = true
    };

    private sealed record TurnoPersistido(
        string Cedula,
        string NombreCompleto,
        string Especialidad,
        int Edad,
        decimal ValorConsulta,
        char Jornada,
        bool EsPrioritario,
        int IndiceDia,
        int IndiceHorario);

    private readonly string _rutaArchivoDatos;

    public RepositorioTurnosJson(string? rutaArchivoDatos = null)
    {
        _rutaArchivoDatos = string.IsNullOrWhiteSpace(rutaArchivoDatos)
            ? Path.Combine(AppContext.BaseDirectory, "turnos_clinica.json")
            : rutaArchivoDatos;
    }

    public TurnoPaciente[] Cargar()
    {
        if (!File.Exists(_rutaArchivoDatos))
        {
            return [];
        }

        try
        {
            string json = File.ReadAllText(_rutaArchivoDatos);
            TurnoPersistido[]? registros = JsonSerializer.Deserialize<TurnoPersistido[]>(json);
            if (registros is null || registros.Length == 0)
            {
                return [];
            }

            TurnoPaciente[] turnos = new TurnoPaciente[registros.Length];
            int validos = 0;

            for (int i = 0; i < registros.Length; i++)
            {
                TurnoPersistido item = registros[i];
                try
                {
                    turnos[validos] = new TurnoPaciente(
                        item.Cedula,
                        item.NombreCompleto,
                        item.Especialidad,
                        item.Edad,
                        item.ValorConsulta,
                        item.Jornada,
                        item.EsPrioritario,
                        item.IndiceDia,
                        item.IndiceHorario);
                    validos++;
                }
                catch (ArgumentException)
                {
                    // Omitir registros corruptos individuales sin perder los válidos.
                }
            }

            if (validos == turnos.Length)
            {
                return turnos;
            }

            TurnoPaciente[] resultado = new TurnoPaciente[validos];
            for (int i = 0; i < validos; i++)
            {
                resultado[i] = turnos[i];
            }
            return resultado;
        }
        catch (Exception)
        {
            // Si el archivo está corrupto o ilegible, iniciar limpio sin interrumpir el sistema.
            return [];
        }
    }

    public void Guardar(TurnoPaciente[] turnos)
    {
        ArgumentNullException.ThrowIfNull(turnos);

        string? directorio = Path.GetDirectoryName(_rutaArchivoDatos);
        if (!string.IsNullOrEmpty(directorio))
        {
            Directory.CreateDirectory(directorio);
        }

        TurnoPersistido[] registros = new TurnoPersistido[turnos.Length];
        for (int i = 0; i < turnos.Length; i++)
        {
            TurnoPaciente t = turnos[i];
            registros[i] = new TurnoPersistido(
                t.Cedula,
                t.NombreCompleto,
                t.Especialidad,
                t.Edad,
                t.ValorConsulta,
                t.Jornada,
                t.EsPrioritario,
                t.IndiceDia,
                t.IndiceHorario);
        }

        string json = JsonSerializer.Serialize(registros, OpcionesJson);
        File.WriteAllText(_rutaArchivoDatos, json);
    }
}
