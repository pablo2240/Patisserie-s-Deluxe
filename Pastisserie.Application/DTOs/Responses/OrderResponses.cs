using Pastisserie.Domain.Enums;

namespace Pastisserie.Application.DTOs.Responses;

/// <summary>
/// Response para información de item de pedido
/// </summary>
public class OrderItemResponse
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}

/// <summary>
/// Response para información de pedido
/// </summary>
public class OrderResponse
{
    public int Id { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public int ClienteId { get; set; }
    public string? ClienteName { get; set; }
    public int? DomiciliarioId { get; set; }
    public string? DomiciliarioName { get; set; }
    public OrderStatus Status { get; set; }
    public string StatusDescription { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Total { get; set; }
    public decimal DistanceKm { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public string? PaymentUrl { get; set; }
    public string? Notes { get; set; }
    public List<OrderItemResponse> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Response para lista de pedidos
/// </summary>
public class OrderListResponse
{
    public List<OrderResponse> Orders { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

/// <summary>
/// Response para resultado de operación de pedido
/// </summary>
public class OrderOperationResponse
{
    public bool Success { get; set; }
    public int? OrderId { get; set; }
    public string? OrderCode { get; set; }
    public string? PaymentUrl { get; set; }
    public string? Message { get; set; }
    public OrderResponse? Order { get; set; }
}
