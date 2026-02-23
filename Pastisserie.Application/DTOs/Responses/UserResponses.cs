using Pastisserie.Domain.Enums;

namespace Pastisserie.Application.DTOs.Responses;

/// <summary>
/// Response para información básica de usuario
/// </summary>
public class UserResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Response para autenticación de usuario
/// </summary>
public class LoginResponse
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? TokenExpiry { get; set; }
    public UserResponse? User { get; set; }
    public string? Message { get; set; }
}

/// <summary>
/// Response para resultado de operación de usuario
/// </summary>
public class UserOperationResponse
{
    public bool Success { get; set; }
    public int? UserId { get; set; }
    public string? Message { get; set; }
    public UserResponse? User { get; set; }
}

/// <summary>
/// Request para refresh token
/// </summary>
public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>
/// Response para refresh token
/// </summary>
public class RefreshTokenResponse
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? TokenExpiry { get; set; }
    public string? Message { get; set; }
}
