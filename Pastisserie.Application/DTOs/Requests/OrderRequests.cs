namespace Pastisserie.Application.DTOs.Requests;

/// <summary>
/// Request para crear un nuevo pedido
/// </summary>
public class CreateOrderRequest
{
    public int ClienteId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal DistanceKm { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

/// <summary>
/// Request para crear un item de pedido
/// </summary>
public class CreateOrderItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}

/// <summary>
/// Request para actualizar el estado de un pedido
/// </summary>
public class UpdateOrderStatusRequest
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
}

/// <summary>
/// Request para asignar un domiciliario a un pedido
/// </summary>
public class AssignDeliveryPersonRequest
{
    public int OrderId { get; set; }
    public int DeliveryPersonId { get; set; }
}

/// <summary>
/// Request para confirmar el pago de un pedido
/// </summary>
public class ConfirmPaymentRequest
{
    public int OrderId { get; set; }
    public string TransactionId { get; set; } = string.Empty;
}
