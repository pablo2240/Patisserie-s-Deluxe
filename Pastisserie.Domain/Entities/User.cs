using Pastisserie.Domain.Enums;
using Pastisserie.Domain.ValueObjects;

namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa un usuario del sistema.
/// Puede ser Cliente, Administrador o Domiciliario.
/// </summary>
public class User
{
    public int Id { get; set; }
    
    /// <summary>Correo electrónico único del usuario</summary>
    public string Email { get; private set; } = string.Empty;
    
    /// <summary>Contraseña hasheada</summary>
    public string PasswordHash { get; private set; } = string.Empty;
    
    /// <summary>Nombre completo</summary>
    public string FullName { get; private set; } = string.Empty;
    
    /// <summary>Número de teléfono</summary>
    public string PhoneNumber { get; private set; } = string.Empty;
    
    /// <summary>Rol del usuario en el sistema</summary>
    public UserRole Role { get; private set; }
    
    /// <summary>Indica si el usuario está activo</summary>
    public bool IsActive { get; private set; } = true;
    
    /// <summary>Fecha de creación del registro</summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>Fecha de última modificación</summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>Token de actualización</summary>
    public string? RefreshToken { get; private set; }

    /// <summary>Fecha de expiración del refresh token</summary>
    public DateTime? RefreshTokenExpiry { get; private set; }

    // Propiedades de navegación
    public Address? Address { get; private set; }
    public ICollection<Order> Orders { get; private set; } = new List<Order>();
    public ICollection<Review> Reviews { get; private set; } = new List<Review>();
    public ICollection<Order> DeliveredOrders { get; private set; } = new List<Order>(); // Para domiciliarios

    // Constructor para EF Core
    private User() { }

    /// <summary>
    /// Constructor estático para crear un nuevo usuario
    /// </summary>
    public static User Create(string email, string passwordHash, string fullName, string phoneNumber, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El email es requerido", nameof(email));
        
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("El nombre completo es requerido", nameof(fullName));

        return new User
        {
            Email = email.ToLowerInvariant().Trim(),
            PasswordHash = passwordHash,
            FullName = fullName.Trim(),
            PhoneNumber = phoneNumber?.Trim() ?? string.Empty,
            Role = role,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Actualiza la información del perfil
    /// </summary>
    public void UpdateProfile(string fullName, string phoneNumber)
    {
        FullName = fullName?.Trim() ?? throw new ArgumentNullException(nameof(fullName));
        PhoneNumber = phoneNumber?.Trim() ?? string.Empty;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Actualiza la contraseña
    /// </summary>
    public void UpdatePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("La contraseña no puede estar vacía", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Asigna una dirección al usuario
    /// </summary>
    public void AssignAddress(Address address)
    {
        Address = address ?? throw new ArgumentNullException(nameof(address));
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Desactiva el usuario (soft delete)
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activa el usuario
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Asigna un refresh token
    /// </summary>
    public void SetRefreshToken(string refreshToken, DateTime expiry)
    {
        RefreshToken = refreshToken;
        RefreshTokenExpiry = expiry;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Limpia el refresh token
    /// </summary>
    public void ClearRefreshToken()
    {
        RefreshToken = null;
        RefreshTokenExpiry = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Verifica si el refresh token es válido
    /// </summary>
    public bool IsRefreshTokenValid(string refreshToken)
    {
        return RefreshToken == refreshToken && 
               RefreshTokenExpiry.HasValue && 
               RefreshTokenExpiry.Value > DateTime.UtcNow;
    }

    /// <summary>
    /// Verifica si el usuario es administrador
    /// </summary>
    public bool IsAdministrator() => Role == UserRole.Administrador;

    /// <summary>
    /// Verifica si el usuario es cliente
    /// </summary>
    public bool IsClient() => Role == UserRole.Cliente;

    /// <summary>
    /// Verifica si el usuario es domiciliario
    /// </summary>
    public bool IsDeliveryPerson() => Role == UserRole.Domiciliario;
}
