using Pastisserie.Domain.Enums;

namespace Pastisserie.Application.DTOs.Requests;

/// <summary>
/// Request para crear un nuevo usuario
/// </summary>
public class CreateUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Cliente;
}

/// <summary>
/// Request para actualizar un usuario existente
/// </summary>
public class UpdateUserRequest
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}

/// <summary>
/// Request para actualizar la contraseña de un usuario
/// </summary>
public class UpdateUserPasswordRequest
{
    public int Id { get; set; }
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

/// <summary>
/// Request para autenticar un usuario
/// </summary>
public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
