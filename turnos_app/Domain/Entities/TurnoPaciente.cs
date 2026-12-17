namespace TurnosApp.Domain.Entities;

/// <summary>
/// Entidad que representa el registro de una cita médica con atributos encapsulados.
/// </summary>
public class TurnoPaciente
{
    private string _cedula = string.Empty;
    private string _nombreCompleto = string.Empty;
    private string _especialidad = string.Empty;
    private int _edad;
    private decimal _valorConsulta;
    private char _jornada;
    private bool _esPrioritario;
    private int _indiceDia;
    private int _indiceHorario;

    public TurnoPaciente(
        string cedula,
        string nombreCompleto,
        string especialidad,
        int edad,
        decimal valorConsulta,
        char jornada,
        bool esPrioritario,
        int indiceDia,
        int indiceHorario)
    {
        Cedula = cedula;
        NombreCompleto = nombreCompleto;
        Especialidad = especialidad;
        Edad = edad;
        ValorConsulta = valorConsulta;
        Jornada = jornada;
        EsPrioritario = esPrioritario;
        IndiceDia = indiceDia;
        IndiceHorario = indiceHorario;
    }

    public string Cedula
    {
        get => _cedula;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La cédula de identidad no puede estar vacía.");
            _cedula = value.Trim();
        }
    }

    public string NombreCompleto
    {
        get => _nombreCompleto;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre completo no puede estar vacío.");
            _nombreCompleto = value.Trim();
        }
    }

    public string Especialidad
    {
        get => _especialidad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La especialidad médica no puede estar vacía.");
            _especialidad = value.Trim();
        }
    }

    public int Edad
    {
        get => _edad;
        set
        {
            if (value < 0 || value > 120)
                throw new ArgumentOutOfRangeException(nameof(Edad), "La edad debe estar entre 0 y 120 años.");
            _edad = value;
        }
    }

    public decimal ValorConsulta
    {
        get => _valorConsulta;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(ValorConsulta), "El valor de la consulta no puede ser negativo.");
            _valorConsulta = value;
        }
    }

    /// <summary>
    /// Inicial de jornada ('M' = Mañana, 'T' = Tarde).
    /// </summary>
    public char Jornada
    {
        get => _jornada;
        set
        {
            char normalizado = char.ToUpperInvariant(value);
            if (normalizado != 'M' && normalizado != 'T')
                throw new ArgumentException("La jornada debe ser 'M' (Mañana) o 'T' (Tarde).");
            _jornada = normalizado;
        }
    }

    public bool EsPrioritario
    {
        get => _esPrioritario;
        set => _esPrioritario = value;
    }

    public int IndiceDia
    {
        get => _indiceDia;
        set => _indiceDia = value;
    }

    public int IndiceHorario
    {
        get => _indiceHorario;
        set => _indiceHorario = value;
    }

    public string DescripcionJornada => Jornada == 'M' ? "Mañana" : "Tarde";

    public string DescripcionPrioridad => EsPrioritario ? "Sí (Prioritaria)" : "No (Regular)";

    public string FormatearResumen(string nombreDia, string rangoHorario)
    {
        return $"Cédula: {Cedula} | Paciente: {NombreCompleto} | Edad: {Edad} | " +
               $"Especialidad: {Especialidad} | Valor: ${ValorConsulta:F2} | " +
               $"Jornada: {Jornada} ({DescripcionJornada}) | Prioritaria: {DescripcionPrioridad} | " +
               $"Turno: {nombreDia} {rangoHorario}";
    }
}
