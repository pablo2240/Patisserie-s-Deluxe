using Pastisserie.Domain.Enums;

namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa un registro de pago.
/// Almacena únicamente información esencial del pago sin datos sensibles.
/// CUMPLIMIENTO PCI-DSS: No almacena tokens, datos de tarjetas ni información de pago sensible.
/// </summary>
public class Payment
{
    /// <summary>Identificador único del pago</summary>
    public int Id { get; set; }

    /// <summary>ID de la orden asociada al pago</summary>
    public int OrderId { get; set; }

    /// <summary>ID de transacción generado por Mercado Pago</summary>
    public string TransactionId { get; private set; } = string.Empty;

    /// <summary>Estado actual del pago (aprobado, rechazado, pendiente, etc.)</summary>
    public PaymentStatus Status { get; private set; }

    /// <summary>Monto del pago en la moneda especificada</summary>
    public decimal Amount { get; private set; }

    /// <summary>Moneda del pago (ej: COP, USD)</summary>
    public string Currency { get; private set; } = "COP";

    /// <summary>Mensaje o descripción del estado del pago</summary>
    public string? StatusMessage { get; private set; }

    /// <summary>Fecha de creación del registro de pago</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Fecha de última actualización del estado</summary>
    public DateTime? UpdatedAt { get; private set; }

    // Navegación
    /// <summary>Orden asociada al pago</summary>
    public Order? Order { get; private set; }

    // Constructor para EF Core
    private Payment() { }

    /// <summary>
    /// Crea un nuevo registro de pago inicial
    /// </summary>
    /// <param name="orderId">ID de la orden</param>
    /// <param name="amount">Monto del pago</param>
    /// <param name="currency">Moneda</param>
    /// <param name="transactionId">ID de transacción de Mercado Pago</param>
    public static Payment Create(
        int orderId,
        decimal amount,
        string currency,
        string transactionId)
    {
        if (orderId <= 0)
            throw new ArgumentException("El ID de orden es requerido", nameof(orderId));

        if (amount <= 0)
            throw new ArgumentException("El monto debe ser mayor a cero", nameof(amount));

        if (string.IsNullOrWhiteSpace(transactionId))
            throw new ArgumentException("El ID de transacción es requerido", nameof(transactionId));

        return new Payment
        {
            OrderId = orderId,
            Amount = amount,
            Currency = currency?.ToUpperInvariant() ?? "COP",
            TransactionId = transactionId,
            Status = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Aprueba el pago (cuando Mercado Pago confirma el pago)
    /// </summary>
    public void Approve(string? statusMessage = null)
    {
        Status = PaymentStatus.Approved;
        StatusMessage = statusMessage ?? "Pago aprobado";
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Rechaza el pago (cuando Mercado Pago rechaza el pago)
    /// </summary>
    public void Reject(string reason)
    {
        Status = PaymentStatus.Rejected;
        StatusMessage = reason ?? "Pago rechazado";
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marca el pago como reembolsado
    /// </summary>
    public void Refund(string? reason = null)
    {
        Status = PaymentStatus.Refunded;
        StatusMessage = reason ?? "Pago reembolsado";
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Actualiza el estado del pago manualmente
    /// </summary>
    public void UpdateStatus(PaymentStatus newStatus, string? message = null)
    {
        Status = newStatus;
        StatusMessage = message;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Verifica si el pago está en un estado específico
    /// </summary>
    public bool IsInStatus(PaymentStatus status) => Status == status;

    /// <summary>
    /// Verifica si el pago puede cambiar a un nuevo estado
    /// </summary>
    public bool CanTransitionTo(PaymentStatus newStatus)
    {
        return (Status, newStatus) switch
        {
            (PaymentStatus.Pending, PaymentStatus.Approved) => true,
            (PaymentStatus.Pending, PaymentStatus.Rejected) => true,
            (PaymentStatus.Approved, PaymentStatus.Refunded) => true,
            _ => false
        };
    }
}
