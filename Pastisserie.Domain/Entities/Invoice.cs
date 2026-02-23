namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa una factura generada automáticamente.
/// </summary>
public class Invoice
{
    public int Id { get; set; }

    /// <summary>Código único de factura (PAT-YYYY-XXXXX)</summary>
    public string InvoiceCode { get; private set; } = string.Empty;

    /// <summary>ID del pedido asociado</summary>
    public int OrderId { get; set; }

    /// <summary>Pedido asociado</summary>
    public Order? Order { get; private set; }

    /// <summary>Nombre del cliente</summary>
    public string ClientName { get; private set; } = string.Empty;

    /// <summary>Dirección de entrega</summary>
    public string DeliveryAddress { get; private set; } = string.Empty;

    /// <summary>Teléfono del cliente</summary>
    public string ClientPhone { get; private set; } = string.Empty;

    /// <summary>Subtotal</summary>
    public decimal Subtotal { get; private set; }

    /// <summary>Costo de envío</summary>
    public decimal ShippingCost { get; private set; }

    /// <summary>Total</summary>
    public decimal Total { get; private set; }

    /// <summary>ID de transacción de Mercado Pago</summary>
    public string TransactionId { get; private set; } = string.Empty;

    /// <summary>URL del PDF de la factura</summary>
    public string? PdfUrl { get; private set; }

    /// <summary>Fecha de generación</summary>
    public DateTime GeneratedAt { get; private set; }

    /// <summary>Indica si el PDF ha sido enviado al cliente</summary>
    public bool IsSent { get; private set; }

    /// <summary>Fecha de envío</summary>
    public DateTime? SentAt { get; private set; }

    // Constructor para EF Core
    private Invoice() { }

    /// <summary>
    /// Crea una nueva factura
    /// </summary>
    public static Invoice Create(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        // Generar código único
        var random = new Random();
        var sequence = random.Next(1, 99999).ToString("D5");
        var invoiceCode = $"PAT-{DateTime.UtcNow.Year}-{sequence}";

        return new Invoice
        {
            InvoiceCode = invoiceCode,
            OrderId = order.Id,
            ClientName = order.Cliente?.FullName ?? "N/A",
            DeliveryAddress = order.DeliveryAddress,
            ClientPhone = order.ClientPhone,
            Subtotal = order.Subtotal,
            ShippingCost = order.ShippingCost,
            Total = order.Total,
            TransactionId = order.TransactionId ?? string.Empty,
            GeneratedAt = DateTime.UtcNow,
            IsSent = false
        };
    }

    /// <summary>
    /// Establece la URL del PDF
    /// </summary>
    public void SetPdfUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("La URL del PDF es requerida", nameof(url));

        PdfUrl = url.Trim();
    }

    /// <summary>
    /// Marca la factura como enviada
    /// </summary>
    public void MarkAsSent()
    {
        if (IsSent)
            throw new InvalidOperationException("La factura ya fue enviada");

        IsSent = true;
        SentAt = DateTime.UtcNow;
    }
}
