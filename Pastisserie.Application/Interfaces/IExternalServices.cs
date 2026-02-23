namespace Pastisserie.Application.Interfaces;

/// <summary>
/// Interfaz para servicio de envío de emails
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Envía un email
    /// </summary>
    Task<bool> SendEmailAsync(string to, string subject, string body);

    /// <summary>
    /// Envía un email de bienvenida
    /// </summary>
    Task<bool> SendWelcomeEmailAsync(string email, string name);

    /// <summary>
    /// Envía un email de recuperación de contraseña
    /// </summary>
    Task<bool> SendPasswordResetEmailAsync(string email, string resetToken);

    /// <summary>
    /// Envía confirmación de pedido
    /// </summary>
    Task<bool> SendOrderConfirmationAsync(string email, string orderCode, decimal total);
}

/// <summary>
/// Interfaz para servicio de notificaciones
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Envía una notificación push
    /// </summary>
    Task<bool> SendPushNotificationAsync(int userId, string title, string message);

    /// <summary>
    /// Envía notificación de nuevo pedido al administrador
    /// </summary>
    Task<bool> NotifyNewOrderAsync(int orderId, decimal total);

    /// <summary>
    /// Envía notificación de cambio de estado al cliente
    /// </summary>
    Task<bool> NotifyOrderStatusChangeAsync(int orderId, string status);

    /// <summary>
    /// Envía notificación al domiciliario de nuevo pedido asignado
    /// </summary>
    Task<bool> NotifyDeliveryPersonAsync(int orderId, string address);
}

/// <summary>
/// Interfaz para gateway de pagos (Mercado Pago)
/// </summary>
public interface IPaymentGatewayService
{
    /// <summary>
    /// Crea una preferencia de pago en Mercado Pago
    /// </summary>
    Task<PaymentTransactionResult> CreateTransactionAsync(decimal amount, string currency, string reference);

    /// <summary>
    /// Obtiene el estado de una transacción
    /// </summary>
    Task<PaymentStatusResult> GetTransactionStatusAsync(string transactionId);

    /// <summary>
    /// Procesa el webhook de Mercado Pago
    /// </summary>
    Task<bool> ProcessWebhookAsync(string payload, string signature);

    /// <summary>
    /// Crea un pago directo con tarjeta (para flujo completo)
    /// </summary>
    Task<PaymentTransactionResult> CreateDirectPaymentAsync(DirectPaymentRequest request);

    /// <summary>
    /// Obtiene el estado detallado de un pago
    /// </summary>
    Task<MercadoPagoPaymentDetail?> GetPaymentDetailAsync(string paymentId);
}

/// <summary>
/// Request para pago directo con tarjeta
/// </summary>
public class DirectPaymentRequest
{
    public decimal TransactionAmount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string PaymentMethodId { get; set; } = string.Empty;
    public string? Token { get; set; }
    public int? IssuerId { get; set; }
    public PayerDto? Payer { get; set; }
    public string ExternalReference { get; set; } = string.Empty;
    public string? NotificationUrl { get; set; }
}

/// <summary>
/// Información del pagador
/// </summary>
public class PayerDto
{
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public IdentificationDto? Identification { get; set; }
}

/// <summary>
/// Identificación del pagador
/// </summary>
public class IdentificationDto
{
    public string Type { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
}

/// <summary>
/// Detalle de pago desde Mercado Pago
/// </summary>
public class MercadoPagoPaymentDetail
{
    public long Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusDetail { get; set; } = string.Empty;
    public decimal TransactionAmount { get; set; }
    public decimal? AmountRefunded { get; set; }
    public string? PaymentMethodId { get; set; }
    public string? ExternalReference { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime? DateApproved { get; set; }
    public DateTime? DateLastUpdated { get; set; }
}

/// <summary>
/// Resultado de transacción de pago
/// </summary>
public class PaymentTransactionResult
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public string? PaymentUrl { get; set; }
    public string? Message { get; set; }
}

/// <summary>
/// Resultado de estado de pago
/// </summary>
public class PaymentStatusResult
{
    public bool Success { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Message { get; set; }
}
