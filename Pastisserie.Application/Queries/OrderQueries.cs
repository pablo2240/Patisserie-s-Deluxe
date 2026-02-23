using MediatR;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Enums;

namespace Pastisserie.Application.Queries;

/// <summary>
/// Query para obtener un pedido por ID
/// </summary>
public class GetOrderByIdQuery : IQuery<OrderResponse?>
{
    public GetOrderByIdQuery(int orderId)
    {
        OrderId = orderId;
    }

    public int OrderId { get; }
}

/// <summary>
/// Query para obtener un pedido por código
/// </summary>
public class GetOrderByCodeQuery : IQuery<OrderResponse?>
{
    public GetOrderByCodeQuery(string orderCode)
    {
        OrderCode = orderCode;
    }

    public string OrderCode { get; }
}

/// <summary>
/// Query para obtener pedidos de un cliente
/// </summary>
public class GetOrdersByClientQuery : IQuery<OrderListResponse>
{
    public GetOrdersByClientQuery(int clientId, int pageNumber = 1, int pageSize = 10)
    {
        ClientId = clientId;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }

    public int ClientId { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
}

/// <summary>
/// Query para obtener pedidos de un domiciliario
/// </summary>
public class GetOrdersByDeliveryPersonQuery : IQuery<OrderListResponse>
{
    public GetOrdersByDeliveryPersonQuery(int deliveryPersonId, int pageNumber = 1, int pageSize = 10)
    {
        DeliveryPersonId = deliveryPersonId;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }

    public int DeliveryPersonId { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
}

/// <summary>
/// Query para obtener pedidos por estado
/// </summary>
public class GetOrdersByStatusQuery : IQuery<OrderListResponse>
{
    public GetOrdersByStatusQuery(OrderStatus status, int pageNumber = 1, int pageSize = 10)
    {
        Status = status;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }

    public OrderStatus Status { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
}

/// <summary>
/// Query para obtener todos los pedidos (admin)
/// </summary>
public class GetAllOrdersQuery : IQuery<OrderListResponse>
{
    public GetAllOrdersQuery(int pageNumber = 1, int pageSize = 10)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
    }

    public int PageNumber { get; }
    public int PageSize { get; }
}
