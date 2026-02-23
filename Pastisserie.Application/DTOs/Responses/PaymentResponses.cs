using Pastisserie.Domain.Enums;

namespace Pastisserie.Application.DTOs.Responses;

/// <summary>
/// Respuesta general de operaciones de pago
/// </summary>
public class PaymentOperationResponse
{
    /// <summary>Indica si la operación fue exitosa</summary>
    public bool Success { get; set; }

    /// <summary>Mensaje descriptivo del resultado</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>ID del pago creado (si aplica)</summary>
    public int? PaymentId { get; set; }

    /// <summary>ID de transacción de Mercado Pago</summary>
    public string? TransactionId { get; set; }

    /// <summary>URL de pago para redireccionar al cliente</summary>
    public string? PaymentUrl { get; set; }

    /// <summary>Estado del pago</summary>
    public PaymentStatus? Status { get; set; }

    /// <summary>Detalles del error (si aplica)</summary>
    public string? ErrorDetails { get; set; }
}

/// <summary>
/// Respuesta detallada de un pago
/// </summary>
public class PaymentDetailResponse
{
    /// <summary>ID del pago</summary>
    public int Id { get; set; }

    /// <summary>ID de la orden asociada</summary>
    public int OrderId { get; set; }

    /// <summary>Código de la orden</summary>
    public string? OrderCode { get; set; }

    /// <summary>ID de transacción de Mercado Pago</summary>
    public string TransactionId { get; set; } = string.Empty;

    /// <summary>Estado actual del pago</summary>
    public PaymentStatus Status { get; set; }

    /// <summary>Descripción del estado</summary>
    public string? StatusMessage { get; set; }

    /// <summary>Monto del pago</summary>
    public decimal Amount { get; set; }

    /// <summary>Moneda del pago</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Fecha de creación</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Fecha de última actualización</summary>
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Respuesta de estado de pago desde Mercado Pago
/// </summary>
public class PaymentStatusResponse
{
    /// <summary>Indica si la consulta fue exitosa</summary>
    public bool Success { get; set; }

    /// <summary>ID de transacción</summary>
    public string? TransactionId { get; set; }

    /// <summary>Estado en Mercado Pago</summary>
    public string? MercadoPagoStatus { get; set; }

    /// <summary>Estado mapeado en nuestro sistema</summary>
    public PaymentStatus? Status { get; set; }

    /// <summary>Monto del pago</summary>
    public decimal Amount { get; set; }

    /// <summary>Mensaje descriptivo</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Detalles adicionales</summary>
    public Dictionary<string, string>? AdditionalInfo { get; set; }
}

/// <summary>
/// Respuesta de webhook procesado
/// </summary>
public class WebhookResponse
{
    /// <summary>Indica si el webhook fue procesado exitosamente</summary>
    public bool Success { get; set; }

    /// <summary>Mensaje descriptivo</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>ID del pago actualizado (si aplica)</summary>
    public int? PaymentId { get; set; }

    /// <summary>Nuevo estado del pago</summary>
    public PaymentStatus? NewStatus { get; set; }
}
