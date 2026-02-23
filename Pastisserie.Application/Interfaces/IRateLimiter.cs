namespace Pastisserie.Application.Interfaces;

/// <summary>
/// Interfaz para el servicio de rate limiting
/// </summary>
public interface IRateLimiter
{
    /// <summary>
    /// Verifica si la acción está permitida según el rate limit
    /// </summary>
    /// <param name="key">Clave única para identificar el cliente (ej. IP, email)</param>
    /// <param name="action">Nombre de la acción (ej. "login", "register")</param>
    /// <returns>True si la acción está permitida</returns>
    bool IsAllowed(string key, string action);

    /// <summary>
    /// Obtiene el número de intentos restantes
    /// </summary>
    int GetRemainingAttempts(string key, string action);
}
