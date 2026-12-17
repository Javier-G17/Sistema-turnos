using TurnosApp.Domain.Entities;
using TurnosApp.Domain.Enums;
using TurnosApp.Domain.Interfaces;

namespace TurnosApp.Infrastructure.Security;

/// <summary>
/// Proveedor de autenticación con credenciales locales de demostración por perfil.
/// </summary>
public sealed class AutenticacionDemoService : IAutenticacionService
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

    public UsuarioSistema? Autenticar(string usuario, string contrasena, RolUsuario rolSeleccionado)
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
