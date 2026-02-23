namespace Pastisserie.Domain.Enums;

/// <summary>
/// Tipos de notificación en el sistema
/// </summary>
public enum NotificationType
{
    /// <summary>Notificación por correo electrónico</summary>
    Email = 1,
    
    /// <summary>Notificación por SMS</summary>
    SMS = 2,
    
    /// <summary>Notificación push (móvil/web)</summary>
    Push = 3
}
