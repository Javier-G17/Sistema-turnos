namespace TurnosApp;

public enum RolUsuario
{
    Administrador,
    PersonalMedico
}

/// <summary>
/// Representa un usuario autenticado dentro del sistema clínico.
/// </summary>
public sealed class UsuarioSistema
{
    public UsuarioSistema(string nombreUsuario, string nombreCompleto, RolUsuario rol)
    {
        NombreUsuario = nombreUsuario;
        NombreCompleto = nombreCompleto;
        Rol = rol;
    }

    public string NombreUsuario { get; }
    public string NombreCompleto { get; }
    public RolUsuario Rol { get; }

    public string NombreRol => Rol == RolUsuario.Administrador ? "Administrador" : "Personal Médico";
}

/// <summary>
/// Administra la validación de credenciales para los roles del sistema.
/// </summary>
public static class GestorAutenticacion
{
    private readonly record struct CuentaDemo(
        string Usuario,
        string Contrasena,
        string NombreCompleto,
        RolUsuario Rol);

    private static readonly CuentaDemo[] Cuentas =
    [
        new("admin", "admin123", "Administrador General", RolUsuario.Administrador),
        new("medico", "medico123", "Personal Médico de Turno", RolUsuario.PersonalMedico)
    ];

    public static UsuarioSistema? Autenticar(string usuario, string contrasena, RolUsuario rolSeleccionado)
    {
        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
        {
            return null;
        }

        string usuarioLimpio = usuario.Trim();

        for (int i = 0; i < Cuentas.Length; i++)
        {
            CuentaDemo cuenta = Cuentas[i];
            if (cuenta.Rol == rolSeleccionado &&
                cuenta.Usuario.Equals(usuarioLimpio, StringComparison.OrdinalIgnoreCase) &&
                cuenta.Contrasena == contrasena)
            {
                return new UsuarioSistema(cuenta.Usuario, cuenta.NombreCompleto, cuenta.Rol);
            }
        }

        return null;
    }
}
