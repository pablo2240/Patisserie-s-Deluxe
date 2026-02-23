using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Pastisserie.API.Middlewares;

/// <summary>
/// Middleware para validar JWT en cada request
/// Intercepta el token del header Authorization: Bearer y valida su vigencia
/// </summary>
public class JwtMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<JwtMiddleware> _logger;

    public JwtMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<JwtMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var token = ExtractTokenFromHeader(context);

        if (!string.IsNullOrEmpty(token))
        {
            try
            {
                var principal = ValidateToken(token);
                if (principal != null)
                {
                    context.User = principal;
                    
                    // Log para debugging (en desarrollo)
                    _logger.LogDebug("Token válido para usuario: {UserId}", 
                        principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Token JWT inválido o expirado");
                // No bloqueamos el request aquí, el atributo [Authorize] lo manejará
            }
        }

        await _next(context);
    }

    /// <summary>
    /// Extrae el token del header Authorization
    /// </summary>
    private static string? ExtractTokenFromHeader(HttpContext context)
    {
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        
        if (string.IsNullOrEmpty(authHeader))
            return null;

        // Formato esperado: "Bearer <token>"
        if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return authHeader.Substring(7);
        }

        return null;
    }

    /// <summary>
    /// Valida el token JWT y retorna el ClaimsPrincipal
    /// </summary>
    private ClaimsPrincipal? ValidateToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(
            Environment.GetEnvironmentVariable("JWT_SECRET_KEY") 
            ?? _configuration["Jwt:Key"] 
            ?? throw new InvalidOperationException("JWT_SECRET_KEY no configurada"));

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? _configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? _configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        try
        {
            var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
            return principal;
        }
        catch
        {
            return null;
        }
    }
}

/// <summary>
/// Extensiones para registrar el middleware
/// </summary>
public static class JwtMiddlewareExtensions
{
    /// <summary>
    /// Registra el JwtMiddleware en el pipeline de la aplicación
    /// </summary>
    public static IApplicationBuilder UseJwtMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<JwtMiddleware>();
    }
}
