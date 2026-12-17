using TurnosApp.Domain.Entities;
using TurnosApp.Domain.Enums;

namespace TurnosApp.Domain.Interfaces;

/// <summary>
/// Contrato del servicio de autenticación de usuarios por rol.
/// </summary>
public interface IAutenticacionService
{
    UsuarioSistema? Autenticar(string usuario, string contrasena, RolUsuario rolSeleccionado);
}
