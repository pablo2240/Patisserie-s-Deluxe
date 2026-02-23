using Pastisserie.Domain.Enums;


namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa un reporte de entrega fallida.
/// </summary>
public class OrderReport
{
    public int Id { get; set; }

    /// <summary>ID del pedido reportado</summary>
    public int OrderId { get; set; }

    /// <summary>Pedido asociado</summary>
    public Order? Order { get; private set; }

    /// <summary>Estado del reporte</summary>
    public ReportStatus Status { get; private set; }

    /// <summary>Descripción del problema</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Tipo de resolución aplicada</summary>
    public ResolutionType? ResolutionType { get; private set; }

    /// <summary>Notas de la resolución</summary>
    public string? ResolutionNotes { get; private set; }

    /// <summary>Fecha de creación del reporte</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Fecha de resolución</summary>
    public DateTime? ResolvedAt { get; private set; }

    /// <summary>Fecha de expiración (3 días después de creado)</summary>
    public DateTime ExpiresAt { get; private set; }

    // Constructor para EF Core
    private OrderReport() { }

    /// <summary>
    /// Crea un nuevo reporte
    /// </summary>
    public static OrderReport Create(int orderId, string description)
    {
        if (orderId <= 0)
            throw new ArgumentException("ID de pedido inválido", nameof(orderId));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("La descripción es requerida", nameof(description));

        var now = DateTime.UtcNow;

        return new OrderReport
        {
            OrderId = orderId,
            Status = ReportStatus.Pendiente,
            Description = description.Trim(),
            CreatedAt = now,
            ExpiresAt = now.AddDays(3) // 3 días para resolver
        };
    }

    /// <summary>
    /// Resuelve el reporte con devolución de pago
    /// </summary>
    public void ResolveWithPaymentRefund(string notes)
    {
        if (Status != ReportStatus.Pendiente)
            throw new InvalidOperationException("El reporte ya fue resuelto");

        Status = ReportStatus.Resuelto;
        ResolutionType = Enums.ResolutionType.DevolucionPago;
        ResolutionNotes = notes?.Trim();
        ResolvedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Resuelve el reporte con devolución de compra
    /// </summary>
    public void ResolveWithProductReturn(string notes)
    {
        if (Status != ReportStatus.Pendiente)
            throw new InvalidOperationException("El reporte ya fue resuelto");

        Status = ReportStatus.Resuelto;
        ResolutionType = Enums.ResolutionType.DevolucionCompra;
        ResolutionNotes = notes?.Trim();
        ResolvedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Verifica si el reporte ha expirado
    /// </summary>
    public bool IsExpired()
    {
        return Status == ReportStatus.Pendiente && DateTime.UtcNow > ExpiresAt;
    }

    /// <summary>
    /// Marca el reporte como expirado
    /// </summary>
    public void MarkAsExpired()
    {
        if (Status != ReportStatus.Pendiente)
            throw new InvalidOperationException("Solo se pueden marcar como expirados los reportes pendientes");

        Status = ReportStatus.Expirado;
    }
}
