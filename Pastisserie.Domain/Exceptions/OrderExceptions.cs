using Pastisserie.Domain.Enums;

namespace Pastisserie.Domain.Exceptions;

public class InvalidOrderStateException : DomainException
{
    public OrderStatus CurrentStatus { get; }
    public OrderStatus TargetStatus { get; }

    public InvalidOrderStateException(OrderStatus currentStatus, OrderStatus targetStatus)
        : base("INVALID_ORDER_STATE", $"No se puede cambiar de {currentStatus} a {targetStatus}")
    {
        CurrentStatus = currentStatus;
        TargetStatus = targetStatus;
    }
}

public class OrderNotFoundException : DomainException
{
    public int OrderId { get; }

    public OrderNotFoundException(int orderId)
        : base("ORDER_NOT_FOUND", $"Pedido con ID {orderId} no encontrado")
    {
        OrderId = orderId;
    }
}

public class PurchaseLimitExceededException : DomainException
{
    public string LimitType { get; }
    public int Limit { get; }
    public int Requested { get; }

    public PurchaseLimitExceededException(string limitType, int limit, int requested)
        : base("PURCHASE_LIMIT_EXCEEDED", $"Se excedió el límite de {limitType}. Máximo: {limit}, Solicitado: {requested}")
    {
        LimitType = limitType;
        Limit = limit;
        Requested = requested;
    }
}
