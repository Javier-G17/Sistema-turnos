namespace TurnosApp.Domain.Catalogos;

/// <summary>
/// Catálogos estáticos de días, horarios y especialidades de la clínica.
/// </summary>
public static class CatalogoClinica
{
    public const int IndiceInicioTarde = 8;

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

    public static bool EsHorarioManana(int indiceHorario)
    {
        return indiceHorario >= 0 && indiceHorario < IndiceInicioTarde;
    }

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

    public static (string Dia, string Horario) ObtenerEtiquetaTurno(int indiceDia, int indiceHorario)
    {
        return (DiasSemana[indiceDia], HorariosAtencion[indiceHorario]);
    }
}
