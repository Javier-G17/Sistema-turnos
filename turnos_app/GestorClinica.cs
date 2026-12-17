using System.Globalization;
using System.Text.Json;

namespace TurnosApp;

/// <summary>
/// Argumentos del evento disparado cuando se registra un nuevo turno médico.
/// </summary>
public sealed class TurnoRegistradoEventArgs : EventArgs
{
    public TurnoRegistradoEventArgs(TurnoPaciente turno, string dia, string horario, int totalTurnos, int capacidadMaxima)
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
/// Argumentos del evento disparado cuando se elimina un turno médico.
/// </summary>
public sealed class TurnoEliminadoEventArgs : EventArgs
{
    public TurnoEliminadoEventArgs(TurnoPaciente turno, string dia, string horario, int totalTurnos, int capacidadMaxima)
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

/// <summary>
/// Clase gestora responsable de administrar los arreglos estáticos,
/// la persistencia en archivo, la lógica de negocio, las validaciones y los eventos del dominio.
/// </summary>
public class GestorClinica
{
    public const int IndiceInicioTarde = 8;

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

    public static readonly string[] Especialidades =
    [
        "Medicina General",
        "Medicina Familiar",
        "Odontología",
        "Pediatría",
        "Psicología",
        "Traumatología"
    ];

    public static readonly string[] DiasSemana =
    [
        "Lunes",
        "Martes",
        "Miércoles",
        "Jueves",
        "Viernes"
    ];

    public static readonly string[] HorariosAtencion =
    [
        // Jornada Mañana ('M') - intervalos de 30 minutos
        "08:00 - 08:30",
        "08:30 - 09:00",
        "09:00 - 09:30",
        "09:30 - 10:00",
        "10:00 - 10:30",
        "10:30 - 11:00",
        "11:00 - 11:30",
        "11:30 - 12:00",
        // Jornada Tarde ('T') - intervalos de 30 minutos
        "14:00 - 14:30",
        "14:30 - 15:00",
        "15:00 - 15:30",
        "15:30 - 16:00",
        "16:00 - 16:30",
        "16:30 - 17:00",
        "17:00 - 17:30",
        "17:30 - 18:00"
    ];

    private readonly TurnoPaciente[] _turnos;
    private readonly bool[,] _disponibilidad;
    private readonly string _rutaArchivoDatos;
    private int _cantidadTurnos;

    /// <summary>
    /// Evento disparado cuando se registra exitosamente un turno en el arreglo.
    /// </summary>
    public event EventHandler<TurnoRegistradoEventArgs>? TurnoRegistrado;

    /// <summary>
    /// Evento disparado cuando se elimina un turno existente del arreglo.
    /// </summary>
    public event EventHandler<TurnoEliminadoEventArgs>? TurnoEliminado;

    /// <summary>
    /// Evento disparado cuando se actualiza la matriz bidimensional de disponibilidad.
    /// </summary>
    public event EventHandler<DisponibilidadActualizadaEventArgs>? DisponibilidadActualizada;

    public GestorClinica(string? rutaArchivoDatos = null)
    {
        int totalDias = DiasSemana.Length;
        int totalHorarios = HorariosAtencion.Length;

        _turnos = new TurnoPaciente[totalDias * totalHorarios];
        _disponibilidad = new bool[totalDias, totalHorarios];
        _rutaArchivoDatos = string.IsNullOrWhiteSpace(rutaArchivoDatos)
            ? Path.Combine(AppContext.BaseDirectory, "turnos_clinica.json")
            : rutaArchivoDatos;
        _cantidadTurnos = 0;

        InicializarDisponibilidad();
        CargarTurnosDesdeArchivo();
    }

    public int CapacidadMaxima => _turnos.Length;
    public int CantidadTurnos => _cantidadTurnos;
    public string RutaArchivoDatos => _rutaArchivoDatos;

    private void InicializarDisponibilidad()
    {
        for (int fila = 0; fila < _disponibilidad.GetLength(0); fila++)
        {
            for (int columna = 0; columna < _disponibilidad.GetLength(1); columna++)
            {
                _disponibilidad[fila, columna] = true; // true = disponible
            }
        }
    }

    public static bool EsHorarioManana(int indiceHorario)
    {
        return indiceHorario >= 0 && indiceHorario < IndiceInicioTarde;
    }

    /// <summary>
    /// Verifica si un espacio en la matriz bidimensional está disponible.
    /// Puede lanzar IndexOutOfRangeException si los índices están fuera de rango.
    /// </summary>
    public bool EstaDisponible(int indiceDia, int indiceHorario)
    {
        return _disponibilidad[indiceDia, indiceHorario];
    }

    /// <summary>
    /// Obtiene el nombre del día y el rango horario para los índices indicados.
    /// </summary>
    public (string Dia, string Horario) ObtenerEtiquetaTurno(int indiceDia, int indiceHorario)
    {
        return (DiasSemana[indiceDia], HorariosAtencion[indiceHorario]);
    }

    /// <summary>
    /// Busca el turno asignado a una celda específica de la matriz, o null si está libre.
    /// </summary>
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

    /// <summary>
    /// Valida que la jornada elegida ('M' o 'T') coincida con la franja del horario seleccionado.
    /// </summary>
    public static bool JornadaCorrespondeAHorario(char jornada, int indiceHorario)
    {
        if (indiceHorario < 0 || indiceHorario >= HorariosAtencion.Length)
        {
            return false;
        }

        char j = char.ToUpperInvariant(jornada);
        return (j == 'M' && EsHorarioManana(indiceHorario)) ||
               (j == 'T' && !EsHorarioManana(indiceHorario));
    }

    /// <summary>
    /// Registra un nuevo turno en el vector unidimensional, actualiza la matriz
    /// de disponibilidad, guarda los cambios y notifica mediante eventos.
    /// </summary>
    public void RegistrarTurno(TurnoPaciente nuevoTurno)
    {
        if (_cantidadTurnos >= _turnos.Length)
        {
            throw new InvalidOperationException("No existen cupos disponibles: el arreglo de turnos está lleno.");
        }

        // Acceso directo a la matriz: lanzará IndexOutOfRangeException si los índices no son válidos.
        if (!_disponibilidad[nuevoTurno.IndiceDia, nuevoTurno.IndiceHorario])
        {
            (string diaOcupado, string horarioOcupado) = ObtenerEtiquetaTurno(nuevoTurno.IndiceDia, nuevoTurno.IndiceHorario);
            throw new InvalidOperationException($"El turno para {diaOcupado} en el horario {horarioOcupado} ya se encuentra ocupado.");
        }

        if (!JornadaCorrespondeAHorario(nuevoTurno.Jornada, nuevoTurno.IndiceHorario))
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

        GuardarTurnosEnArchivo();

        (string dia, string horario) = ObtenerEtiquetaTurno(nuevoTurno.IndiceDia, nuevoTurno.IndiceHorario);
        OnTurnoRegistrado(new TurnoRegistradoEventArgs(nuevoTurno, dia, horario, _cantidadTurnos, _turnos.Length));

        int disponibles = ContarCuposDisponibles();
        OnDisponibilidadActualizada(new DisponibilidadActualizadaEventArgs(disponibles, _turnos.Length - disponibles));
    }

    /// <summary>
    /// Elimina un turno registrado por su cédula, día y horario; compacta el vector,
    /// libera el espacio en la matriz y guarda los cambios en disco.
    /// </summary>
    public void EliminarTurno(string cedula, int indiceDia, int indiceHorario)
    {
        int indiceEncontrado = -1;
        for (int i = 0; i < _cantidadTurnos; i++)
        {
            if (_turnos[i].Cedula.Equals(cedula, StringComparison.OrdinalIgnoreCase) &&
                _turnos[i].IndiceDia == indiceDia &&
                _turnos[i].IndiceHorario == indiceHorario)
            {
                indiceEncontrado = i;
                break;
            }
        }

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

        GuardarTurnosEnArchivo();

        (string dia, string horario) = ObtenerEtiquetaTurno(indiceDia, indiceHorario);
        OnTurnoEliminado(new TurnoEliminadoEventArgs(turnoEliminado, dia, horario, _cantidadTurnos, _turnos.Length));

        int disponibles = ContarCuposDisponibles();
        OnDisponibilidadActualizada(new DisponibilidadActualizadaEventArgs(disponibles, _turnos.Length - disponibles));
    }

    private void GuardarTurnosEnArchivo()
    {
        string? directorio = Path.GetDirectoryName(_rutaArchivoDatos);
        if (!string.IsNullOrEmpty(directorio))
        {
            Directory.CreateDirectory(directorio);
        }

        TurnoPersistido[] registros = new TurnoPersistido[_cantidadTurnos];
        for (int i = 0; i < _cantidadTurnos; i++)
        {
            TurnoPaciente t = _turnos[i];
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

    private void CargarTurnosDesdeArchivo()
    {
        if (!File.Exists(_rutaArchivoDatos))
        {
            return;
        }

        try
        {
            string json = File.ReadAllText(_rutaArchivoDatos);
            TurnoPersistido[]? registros = JsonSerializer.Deserialize<TurnoPersistido[]>(json);
            if (registros is null)
            {
                return;
            }

            for (int i = 0; i < registros.Length && _cantidadTurnos < _turnos.Length; i++)
            {
                TurnoPersistido item = registros[i];
                if (item.IndiceDia < 0 || item.IndiceDia >= DiasSemana.Length ||
                    item.IndiceHorario < 0 || item.IndiceHorario >= HorariosAtencion.Length ||
                    !_disponibilidad[item.IndiceDia, item.IndiceHorario])
                {
                    continue;
                }

                TurnoPaciente turno = new(
                    item.Cedula,
                    item.NombreCompleto,
                    item.Especialidad,
                    item.Edad,
                    item.ValorConsulta,
                    item.Jornada,
                    item.EsPrioritario,
                    item.IndiceDia,
                    item.IndiceHorario);

                _turnos[_cantidadTurnos] = turno;
                _cantidadTurnos++;
                _disponibilidad[turno.IndiceDia, turno.IndiceHorario] = false;
            }
        }
        catch (Exception)
        {
            // Si el archivo está corrupto o ilegible, iniciar con estructuras limpias sin interrumpir el sistema.
            InicializarDisponibilidad();
            _cantidadTurnos = 0;
        }
    }

    private void OnTurnoRegistrado(TurnoRegistradoEventArgs e)
    {
        TurnoRegistrado?.Invoke(this, e);
    }

    private void OnTurnoEliminado(TurnoEliminadoEventArgs e)
    {
        TurnoEliminado?.Invoke(this, e);
    }

    private void OnDisponibilidadActualizada(DisponibilidadActualizadaEventArgs e)
    {
        DisponibilidadActualizada?.Invoke(this, e);
    }

    private bool ExisteTurnoEnHorarioParaCedula(string cedula, int indiceDia, int indiceHorario)
    {
        for (int i = 0; i < _cantidadTurnos; i++)
        {
            if (_turnos[i].Cedula.Equals(cedula, StringComparison.OrdinalIgnoreCase) &&
                _turnos[i].IndiceDia == indiceDia &&
                _turnos[i].IndiceHorario == indiceHorario)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Retorna una copia de los turnos registrados hasta el índice de control actual.
    /// </summary>
    public TurnoPaciente[] ObtenerTodosLosTurnos()
    {
        TurnoPaciente[] resultado = new TurnoPaciente[_cantidadTurnos];
        for (int i = 0; i < _cantidadTurnos; i++)
        {
            resultado[i] = _turnos[i];
        }

        return resultado;
    }

    /// <summary>
    /// Retorna una copia de los turnos con atención prioritaria.
    /// </summary>
    public TurnoPaciente[] ObtenerTurnosPrioritarios()
    {
        TurnoPaciente[] temporales = new TurnoPaciente[_cantidadTurnos];
        int contador = 0;

        for (int i = 0; i < _cantidadTurnos; i++)
        {
            if (_turnos[i].EsPrioritario)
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

    /// <summary>
    /// Consulta turnos por cédula exacta o por especialidad médica (sin distinguir mayúsculas ni tildes).
    /// </summary>
    public TurnoPaciente[] ConsultarTurnos(int criterio, string valorBusqueda)
    {
        if (string.IsNullOrWhiteSpace(valorBusqueda))
        {
            throw new ArgumentException("El criterio de búsqueda no puede estar vacío.");
        }

        string filtro = valorBusqueda.Trim();
        TurnoPaciente[] coincidenciasTemporales = new TurnoPaciente[_cantidadTurnos];
        int contadorCoincidencias = 0;
        CompareInfo comparador = CultureInfo.CurrentCulture.CompareInfo;

        for (int i = 0; i < _cantidadTurnos; i++)
        {
            bool coincide = criterio switch
            {
                1 => _turnos[i].Cedula.Equals(filtro, StringComparison.OrdinalIgnoreCase),
                2 => comparador.IndexOf(
                    _turnos[i].Especialidad,
                    filtro,
                    CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0,
                _ => throw new ArgumentException("Criterio de consulta no válido. Use 1 (Cédula) o 2 (Especialidad).")
            };

            if (coincide)
            {
                coincidenciasTemporales[contadorCoincidencias] = _turnos[i];
                contadorCoincidencias++;
            }
        }

        TurnoPaciente[] resultado = new TurnoPaciente[contadorCoincidencias];
        for (int i = 0; i < contadorCoincidencias; i++)
        {
            resultado[i] = coincidenciasTemporales[i];
        }

        return resultado;
    }

    /// <summary>
    /// Obtiene una copia de la matriz bidimensional de disponibilidad.
    /// </summary>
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
}
