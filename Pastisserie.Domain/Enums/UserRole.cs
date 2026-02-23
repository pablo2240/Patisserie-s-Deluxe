namespace Pastisserie.Domain.Enums;

/// <summary>
/// Roles de usuario en el sistema Pastisserie
/// </summary>
public enum UserRole
{
    /// <summary>Cliente final que realiza pedidos</summary>
    Cliente = 1,
    
    /// <summary>Administrador del sistema</summary>
    Administrador = 2,
    
    /// <summary>Domiciliario que entrega pedidos</summary>
    Domiciliario = 3
}
