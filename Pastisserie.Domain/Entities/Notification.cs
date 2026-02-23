using Pastisserie.Domain.Enums;

namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa una notificación del sistema.
/// </summary>
public class Notification
{
    public int Id { get; set; }

    /// <summary>ID del usuario destinatario</summary>
    public int UserId { get; set; }

    /// <summary>Usuario destinatario</summary>
    public User? User { get; private set; }

    /// <summary>Tipo de notificación</summary>
    public NotificationType Type { get; private set; }

    /// <summary>Título de la notificación</summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>Mensaje de la notificación</summary>
    public string Message { get; private set; } = string.Empty;

    /// <summary>Datos adicionales en formato JSON</summary>
    public string? AdditionalData { get; private set; }

    /// <summary>Indica si la notificación ha sido leída</summary>
    public bool IsRead { get; private set; }

    /// <summary>Fecha de creación</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Fecha de lectura</summary>
    public DateTime? ReadAt { get; private set; }

    // Constructor para EF Core
    private Notification() { }

    /// <summary>
    /// Crea una nueva notificación
    /// </summary>
    public static Notification Create(int userId, NotificationType type, string title, string message, string? additionalData = null)
    {
        if (userId <= 0)
            throw new ArgumentException("ID de usuario inválido", nameof(userId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("El título es requerido", nameof(title));

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("El mensaje es requerido", nameof(message));

        return new Notification
        {
            UserId = userId,
            Type = type,
            Title = title.Trim(),
            Message = message.Trim(),
            AdditionalData = additionalData?.Trim(),
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Marca la notificación como leída
    /// </summary>
    public void MarkAsRead()
    {
        if (IsRead)
            throw new InvalidOperationException("La notificación ya fue leída");

        IsRead = true;
        ReadAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marca la notificación como no leída
    /// </summary>
    public void MarkAsUnread()
    {
        IsRead = false;
        ReadAt = null;
    }
}
