using TurnosApp.Domain.Enums;

namespace TurnosApp.Domain.Entities;

/// <summary>
/// Representa un usuario autenticado dentro del sistema clínico.
/// </summary>
public sealed class UsuarioSistema
{
    public UsuarioSistema(string nombreUsuario, string nombreCompleto, RolUsuario rol)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new ArgumentException("El nombre de usuario no puede estar vacío.", nameof(nombreUsuario));
        if (string.IsNullOrWhiteSpace(nombreCompleto))
            throw new ArgumentException("El nombre completo no puede estar vacío.", nameof(nombreCompleto));

        NombreUsuario = nombreUsuario.Trim();
        NombreCompleto = nombreCompleto.Trim();
        Rol = rol;
    }

    public string NombreUsuario { get; }
    public string NombreCompleto { get; }
    public RolUsuario Rol { get; }

    public string NombreRol => Rol == RolUsuario.Administrador ? "Administrador" : "Personal Médico";
}
