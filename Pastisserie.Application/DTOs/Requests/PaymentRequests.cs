namespace Pastisserie.Application.DTOs.Requests;

/// <summary>
/// Request para crear un nuevo pago en Mercado Pago
/// </summary>
public class CreatePaymentRequest
{
    /// <summary>ID de la orden asociada al pago (obligatorio)</summary>
    public int OrderId { get; set; }

    /// <summary>Monto del pago (obligatorio)</summary>
    public decimal Amount { get; set; }

    /// <summary>Moneda del pago (default: COP)</summary>
    public string Currency { get; set; } = "COP";

    /// <summary>Descripción del pago</summary>
    public string? Description { get; set; }

    /// <summary>Email del cliente para notificaciones de Mercado Pago</summary>
    public string? CustomerEmail { get; set; }

    /// <summary>Nombre del cliente</summary>
    public string? CustomerName { get; set; }

    /// <summary>Teléfono del cliente</summary>
    public string? CustomerPhone { get; set; }

    /// <summary>URL de retorno después del pago</summary>
    public string? ReturnUrl { get; set; }
}

/// <summary>
/// Request para confirmar un pago manualmente
/// </summary>
public class ConfirmPaymentByIdRequest
{
    /// <summary>ID del pago en nuestro sistema</summary>
    public int PaymentId { get; set; }

    /// <summary>ID de transacción de Mercado Pago</summary>
    public string TransactionId { get; set; } = string.Empty;
}

/// <summary>
/// Request para consultar el estado de un pago
/// </summary>
public class GetPaymentStatusRequest
{
    /// <summary>ID del pago en nuestro sistema</summary>
    public int PaymentId { get; set; }
}

/// <summary>
/// Request para procesar webhook de Mercado Pago
/// </summary>
public class WebhookPaymentRequest
{
    /// <summary>Tipo de notificación</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>ID del pago en Mercado Pago</summary>
    public long? DataId { get; set; }

    /// <summary>Contenido original del webhook</summary>
    public string? RawPayload { get; set; }
}
