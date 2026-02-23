using Pastisserie.Domain.Enums;

namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa el historial de cambios de estado de un pedido.
/// </summary>
public class OrderStateHistory
{
    public int Id { get; set; }

    /// <summary>ID del pedido</summary>
    public int OrderId { get; set; }

    /// <summary>Estado del pedido</summary>
    public OrderStatus Status { get; private set; }

    /// <summary>Reason o nota del cambio de estado</summary>
    public string Reason { get; private set; } = string.Empty;

    /// <summary>Fecha del cambio de estado</summary>
    public DateTime ChangedAt { get; private set; }

    // Navegación
    public Order? Order { get; private set; }

    // Constructor para EF Core
    private OrderStateHistory() { }

    /// <summary>
    /// Crea un nuevo registro de historial
    /// </summary>
    public static OrderStateHistory Create(int orderId, OrderStatus status, string reason)
    {
        if (orderId <= 0)
            throw new ArgumentException("ID de pedido inválido", nameof(orderId));

        return new OrderStateHistory
        {
            OrderId = orderId,
            Status = status,
            Reason = reason?.Trim() ?? string.Empty,
            ChangedAt = DateTime.UtcNow
        };
    }
}
