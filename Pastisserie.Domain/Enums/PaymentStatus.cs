namespace Pastisserie.Domain.Enums;

/// <summary>
/// Estados de pago en el sistema
/// </summary>
public enum PaymentStatus
{
    /// <summary>Pago pendiente de confirmación</summary>
    Pending = 1,
    
    /// <summary>Pago aprobado y confirmado</summary>
    Approved = 2,
    
    /// <summary>Pago rechazado o fallido</summary>
    Rejected = 3,
    
    /// <summary>Pago reembolsado al cliente</summary>
    Refunded = 4
}
