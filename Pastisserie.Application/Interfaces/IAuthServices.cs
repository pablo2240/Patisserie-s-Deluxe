using System.Security.Claims;
using Pastisserie.Domain.Entities;

namespace Pastisserie.Application.Interfaces;

/// <summary>
/// Interfaz para servicio de gestión de contraseñas
/// </summary>
public interface IPasswordService
{
    /// <summary>
    /// Hashea una contraseña
    /// </summary>
    string HashPassword(string password);

    /// <summary>
    /// Verifica si una contraseña coincide con su hash
    /// </summary>
    bool VerifyPassword(string password, string hash);
}

/// <summary>
/// Interfaz para servicio de generación de tokens JWT
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Genera un token JWT para el usuario
    /// </summary>
    string GenerateToken(User user);

    /// <summary>
    /// Genera un refresh token
    /// </summary>
    string GenerateRefreshToken();

    /// <summary>
    /// Valida un token JWT
    /// </summary>
    bool ValidateToken(string token);

    /// <summary>
    /// Extrae el ID de usuario del token
    /// </summary>
    int? GetUserIdFromToken(string token);

    /// <summary>
    /// Obtiene los claims del token
    /// </summary>
    ClaimsPrincipal? GetClaimsFromToken(string token);

    /// <summary>
    /// Obtiene los roles del usuario desde el token
    /// </summary>
    IEnumerable<string> GetRolesFromToken(string token);
}
