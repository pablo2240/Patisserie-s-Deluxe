using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pastisserie.Application.DTOs.Requests;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Application.Interfaces;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.API.Controllers;

/// <summary>
/// Controlador para la gestión de autenticación de usuarios
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;
    private readonly IRateLimiter _rateLimiter;

    public AuthController(
        IPasswordService passwordService,
        ITokenService tokenService,
        IUserRepository userRepository,
        IConfiguration configuration,
        ILogger<AuthController> logger,
        IRateLimiter rateLimiter)
    {
        _passwordService = passwordService;
        _tokenService = tokenService;
        _userRepository = userRepository;
        _configuration = configuration;
        _logger = logger;
        _rateLimiter = rateLimiter;
    }

    /// <summary>
    /// Registra un nuevo usuario en el sistema
    /// </summary>
    /// <param name="request">Datos del usuario a registrar</param>
    /// <returns>Resultado del registro</returns>
    /// <response code="201">Usuario registrado exitosamente</response>
    /// <response code="400">Datos inválidos o usuario ya existe</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserOperationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(UserOperationResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] CreateUserRequest request)
    {
        try
        {
            // Validar que el email no exista
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return BadRequest(new UserOperationResponse
                {
                    Success = false,
                    Message = "El correo electrónico ya está registrado"
                });
            }

            // Hashear la contraseña
            var passwordHash = _passwordService.HashPassword(request.Password);

            // Crear el usuario usando el factory method del dominio
            var newUser = Domain.Entities.User.Create(
                request.Email,
                passwordHash,
                request.FullName,
                request.PhoneNumber,
                request.Role);

            // Guardar en la base de datos (el repositorio ya guarda los cambios)
            await _userRepository.AddAsync(newUser);

            _logger.LogInformation("Usuario registrado exitosamente: {Email}", request.Email);

            return CreatedAtAction(nameof(Login), new { }, new UserOperationResponse
            {
                Success = true,
                UserId = newUser.Id,
                Message = "Usuario registrado exitosamente",
                User = MapToUserResponse(newUser)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar usuario");
            return StatusCode(500, new UserOperationResponse
            {
                Success = false,
                Message = "Error al registrar el usuario"
            });
        }
    }

    /// <summary>
    /// Inicia sesión con credenciales de usuario
    /// </summary>
    /// <param name="request">Credenciales del usuario</param>
    /// <returns>Token de acceso y refresh token</returns>
    /// <response code="200">Login exitoso</response>
    /// <response code="401">Credenciales inválidas</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            // Rate limiting: máximo 5 intentos por minuto
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            if (!_rateLimiter.IsAllowed(clientIp, "login"))
            {
                return StatusCode(StatusCodes.Status429TooManyRequests, new LoginResponse
                {
                    Success = false,
                    Message = "Demasiados intentos de inicio de sesión. Intenta de nuevo en un minuto."
                });
            }

            // Buscar usuario por email
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
            {
                return Unauthorized(new LoginResponse
                {
                    Success = false,
                    Message = "Credenciales inválidas"
                });
            }

            // Verificar contraseña
            if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash))
            {
                return Unauthorized(new LoginResponse
                {
                    Success = false,
                    Message = "Credenciales inválidas"
                });
            }

            // Verificar si el usuario está activo
            if (!user.IsActive)
            {
                return Unauthorized(new LoginResponse
                {
                    Success = false,
                    Message = "La cuenta está deshabilitada"
                });
            }

            // Generar tokens
            var token = _tokenService.GenerateToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(
                int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "7"));

            // Guardar refresh token
            user.SetRefreshToken(refreshToken, refreshTokenExpiry);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("Login exitoso para usuario: {Email}", request.Email);

            return Ok(new LoginResponse
            {
                Success = true,
                Token = token,
                RefreshToken = refreshToken,
                TokenExpiry = DateTime.UtcNow.AddMinutes(
                    int.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "60")),
                User = MapToUserResponse(user),
                Message = "Login exitoso"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al iniciar sesión");
            return StatusCode(500, new LoginResponse
            {
                Success = false,
                Message = "Error al iniciar sesión"
            });
        }
    }

    /// <summary>
    /// Renueva el token de acceso usando un refresh token
    /// </summary>
    /// <param name="request">Refresh token</param>
    /// <returns>Nuevos tokens de acceso</returns>
    /// <response code="200">Token renovado exitosamente</response>
    /// <response code="401">Refresh token inválido o expirado</response>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(RefreshTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RefreshTokenResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        try
        {
            // Obtener el ID de usuario del token actual
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new RefreshTokenResponse
                {
                    Success = false,
                    Message = "Token de acceso inválido"
                });
            }

            // Buscar usuario
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return Unauthorized(new RefreshTokenResponse
                {
                    Success = false,
                    Message = "Usuario no encontrado"
                });
            }

            // Verificar refresh token
            if (!user.IsRefreshTokenValid(request.RefreshToken))
            {
                return Unauthorized(new RefreshTokenResponse
                {
                    Success = false,
                    Message = "Refresh token inválido o expirado"
                });
            }

            // Generar nuevos tokens
            var newToken = _tokenService.GenerateToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken();
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(
                int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "7"));

            // Actualizar refresh token
            user.SetRefreshToken(newRefreshToken, refreshTokenExpiry);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("Refresh token exitoso para usuario: {Email}", user.Email);

            return Ok(new RefreshTokenResponse
            {
                Success = true,
                Token = newToken,
                RefreshToken = newRefreshToken,
                TokenExpiry = DateTime.UtcNow.AddMinutes(
                    int.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "60")),
                Message = "Token renovado exitosamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al renovar token");
            return StatusCode(500, new RefreshTokenResponse
            {
                Success = false,
                Message = "Error al renovar el token"
            });
        }
    }

    /// <summary>
    /// Cierra la sesión del usuario
    /// </summary>
    /// <returns>Resultado del cierre de sesión</returns>
    /// <response code="200">Sesión cerrada exitosamente</response>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(UserOperationResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return BadRequest(new UserOperationResponse
                {
                    Success = false,
                    Message = "Token de acceso inválido"
                });
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new UserOperationResponse
                {
                    Success = false,
                    Message = "Usuario no encontrado"
                });
            }

            // Limpiar refresh token
            user.ClearRefreshToken();
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("Logout exitoso para usuario: {Email}", user.Email);

            return Ok(new UserOperationResponse
            {
                Success = true,
                Message = "Sesión cerrada exitosamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cerrar sesión");
            return StatusCode(500, new UserOperationResponse
            {
                Success = false,
                Message = "Error al cerrar sesión"
            });
        }
    }

    /// <summary>
    /// Obtiene la información del usuario actual
    /// </summary>
    /// <returns>Información del usuario</returns>
    /// <response code="200">Información del usuario</response>
    /// <response code="401">No autorizado</response>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(UserOperationResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUser()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new UserOperationResponse
                {
                    Success = false,
                    Message = "Token de acceso inválido"
                });
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new UserOperationResponse
                {
                    Success = false,
                    Message = "Usuario no encontrado"
                });
            }

            return Ok(MapToUserResponse(user));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener información del usuario");
            return StatusCode(500, new UserOperationResponse
            {
                Success = false,
                Message = "Error al obtener información del usuario"
            });
        }
    }

    private static UserResponse MapToUserResponse(Domain.Entities.User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}
