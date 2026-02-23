using MediatR;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.Application.Queries.Handlers;

/// <summary>
/// Handler para GetOrderByIdQuery
/// </summary>
public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderResponse?>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderByIdHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderResponse?> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(query.OrderId);
        return order == null ? null : MapToResponse(order);
    }

    private static OrderResponse MapToResponse(Order order) => new()
    {
        Id = order.Id,
        OrderCode = order.OrderCode,
        ClienteId = order.ClienteId,
        ClienteName = order.Cliente?.FullName,
        DomiciliarioId = order.DomiciliarioId,
        DomiciliarioName = order.Domiciliario?.FullName,
        Status = order.Status,
        StatusDescription = order.Status.ToString(),
        Subtotal = order.Subtotal,
        ShippingCost = order.ShippingCost,
        Total = order.Total,
        DistanceKm = order.DistanceKm,
        DeliveryAddress = order.DeliveryAddress,
        ClientPhone = order.ClientPhone,
        TransactionId = order.TransactionId,
        PaymentUrl = order.PaymentUrl,
        Notes = order.Notes,
        Items = order.Items.Select(i => new OrderItemResponse
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            ProductImageUrl = i.Product?.ImageUrl,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            Subtotal = i.TotalPrice
        }).ToList(),
        CreatedAt = order.CreatedAt,
        UpdatedAt = order.UpdatedAt
    };
}

/// <summary>
/// Handler para GetOrderByCodeQuery
/// </summary>
public class GetOrderByCodeHandler : IRequestHandler<GetOrderByCodeQuery, OrderResponse?>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderByCodeHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderResponse?> Handle(GetOrderByCodeQuery query, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByTransactionIdAsync(query.OrderCode);
        // Also check by order code - we need to search through all orders
        var orders = await _orderRepository.GetAllAsync();
        order = orders.FirstOrDefault(o => o.OrderCode == query.OrderCode);
        
        if (order == null) return null;
        
        order = await _orderRepository.GetByIdWithItemsAsync(order.Id);
        return order == null ? null : MapToResponse(order!);
    }

    private static OrderResponse MapToResponse(Order order) => new()
    {
        Id = order.Id,
        OrderCode = order.OrderCode,
        ClienteId = order.ClienteId,
        ClienteName = order.Cliente?.FullName,
        Status = order.Status,
        StatusDescription = order.Status.ToString(),
        Total = order.Total,
        DeliveryAddress = order.DeliveryAddress,
        ClientPhone = order.ClientPhone,
        CreatedAt = order.CreatedAt
    };
}

/// <summary>
/// Handler para GetOrdersByClientQuery
/// </summary>
public class GetOrdersByClientHandler : IRequestHandler<GetOrdersByClientQuery, OrderListResponse>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersByClientHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderListResponse> Handle(GetOrdersByClientQuery query, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetByClientIdAsync(query.ClientId);
        var orderList = orders.ToList();
        
        var pagedOrders = orderList
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MapToResponse)
            .ToList();

        return new OrderListResponse
        {
            Orders = pagedOrders,
            TotalCount = orderList.Count,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    private static OrderResponse MapToResponse(Order order) => new()
    {
        Id = order.Id,
        OrderCode = order.OrderCode,
        ClienteId = order.ClienteId,
        ClienteName = order.Cliente?.FullName,
        DomiciliarioId = order.DomiciliarioId,
        Status = order.Status,
        StatusDescription = order.Status.ToString(),
        Subtotal = order.Subtotal,
        ShippingCost = order.ShippingCost,
        Total = order.Total,
        DeliveryAddress = order.DeliveryAddress,
        ClientPhone = order.ClientPhone,
        CreatedAt = order.CreatedAt,
        UpdatedAt = order.UpdatedAt
    };
}

/// <summary>
/// Handler para GetOrdersByDeliveryPersonQuery
/// </summary>
public class GetOrdersByDeliveryPersonHandler : IRequestHandler<GetOrdersByDeliveryPersonQuery, OrderListResponse>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersByDeliveryPersonHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderListResponse> Handle(GetOrdersByDeliveryPersonQuery query, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetByDeliveryPersonIdAsync(query.DeliveryPersonId);
        var orderList = orders.ToList();
        
        var pagedOrders = orderList
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MapToResponse)
            .ToList();

        return new OrderListResponse
        {
            Orders = pagedOrders,
            TotalCount = orderList.Count,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    private static OrderResponse MapToResponse(Order order) => new()
    {
        Id = order.Id,
        OrderCode = order.OrderCode,
        ClienteId = order.ClienteId,
        ClienteName = order.Cliente?.FullName,
        DomiciliarioId = order.DomiciliarioId,
        Status = order.Status,
        StatusDescription = order.Status.ToString(),
        Total = order.Total,
        DeliveryAddress = order.DeliveryAddress,
        ClientPhone = order.ClientPhone,
        CreatedAt = order.CreatedAt,
        UpdatedAt = order.UpdatedAt
    };
}

/// <summary>
/// Handler para GetOrdersByStatusQuery
/// </summary>
public class GetOrdersByStatusHandler : IRequestHandler<GetOrdersByStatusQuery, OrderListResponse>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersByStatusHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderListResponse> Handle(GetOrdersByStatusQuery query, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetByStatusAsync(query.Status);
        var orderList = orders.ToList();
        
        var pagedOrders = orderList
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MapToResponse)
            .ToList();

        return new OrderListResponse
        {
            Orders = pagedOrders,
            TotalCount = orderList.Count,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    private static OrderResponse MapToResponse(Order order) => new()
    {
        Id = order.Id,
        OrderCode = order.OrderCode,
        ClienteId = order.ClienteId,
        ClienteName = order.Cliente?.FullName,
        DomiciliarioId = order.DomiciliarioId,
        Status = order.Status,
        StatusDescription = order.Status.ToString(),
        Total = order.Total,
        DeliveryAddress = order.DeliveryAddress,
        ClientPhone = order.ClientPhone,
        CreatedAt = order.CreatedAt,
        UpdatedAt = order.UpdatedAt
    };
}

/// <summary>
/// Handler para GetAllOrdersQuery
/// </summary>
public class GetAllOrdersHandler : IRequestHandler<GetAllOrdersQuery, OrderListResponse>
{
    private readonly IOrderRepository _orderRepository;

    public GetAllOrdersHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderListResponse> Handle(GetAllOrdersQuery query, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetAllAsync();
        var orderList = orders.ToList();
        
        var pagedOrders = orderList
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MapToResponse)
            .ToList();

        return new OrderListResponse
        {
            Orders = pagedOrders,
            TotalCount = orderList.Count,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    private static OrderResponse MapToResponse(Order order) => new()
    {
        Id = order.Id,
        OrderCode = order.OrderCode,
        ClienteId = order.ClienteId,
        ClienteName = order.Cliente?.FullName,
        DomiciliarioId = order.DomiciliarioId,
        DomiciliarioName = order.Domiciliario?.FullName,
        Status = order.Status,
        StatusDescription = order.Status.ToString(),
        Subtotal = order.Subtotal,
        ShippingCost = order.ShippingCost,
        Total = order.Total,
        DistanceKm = order.DistanceKm,
        DeliveryAddress = order.DeliveryAddress,
        ClientPhone = order.ClientPhone,
        TransactionId = order.TransactionId,
        PaymentUrl = order.PaymentUrl,
        Notes = order.Notes,
        CreatedAt = order.CreatedAt,
        UpdatedAt = order.UpdatedAt
    };
}
