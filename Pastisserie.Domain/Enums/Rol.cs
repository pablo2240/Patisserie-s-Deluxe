namespace Pastisserie.Domain.Enums;

/// <summary>
/// Roles disponibles en el sistema Pastisserie
/// Implementa RBAC (Role-Based Access Control)
/// </summary>
public enum Rol
{
    /// <summary>Usuario invitado con acceso limitado</summary>
    Guest = 0,
    
    /// <summary>Usuario estándar con acceso regular</summary>
    User = 1,
    
    /// <summary>Administrador con acceso completo al sistema</summary>
    Admin = 2
}
