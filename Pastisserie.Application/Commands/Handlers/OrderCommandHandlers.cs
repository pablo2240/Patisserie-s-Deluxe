using MediatR;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Application.Interfaces;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.Application.Commands.Handlers;

/// <summary>
/// Handler para CreateOrderCommand
/// </summary>
public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, OrderOperationResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IPaymentGatewayService _paymentGateway;

    public CreateOrderHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IPaymentGatewayService paymentGateway)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _paymentGateway = paymentGateway;
    }

    public async Task<OrderOperationResponse> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        // Validar stock de productos y obtener los productos
        var products = new Dictionary<int, Product>();
        foreach (var item in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null)
            {
                return new OrderOperationResponse
                {
                    Success = false,
                    Message = $"Producto con ID {item.ProductId} no encontrado"
                };
            }

            if (!product.HasStock(item.Quantity))
            {
                return new OrderOperationResponse
                {
                    Success = false,
                    Message = $"Stock insuficiente para el producto: {product.Name}"
                };
            }

            products[item.ProductId] = product;
        }

        // Crear el pedido usando el factory method del dominio
        var order = Order.Create(
            request.ClienteId,
            request.Subtotal,
            request.ShippingCost,
            request.DistanceKm,
            request.DeliveryAddress,
            request.ClientPhone,
            request.Notes
        );

        // Agregar los items al pedido usando el método correcto
        foreach (var item in request.Items)
        {
            var product = products[item.ProductId];
            var orderItem = OrderItem.Create(0, product, item.Quantity);
            order.AddItem(orderItem);

            // Reservar stock
            product.ReserveStock(item.Quantity);
            await _productRepository.UpdateAsync(product);
        }

        // Crear transacción de pago en Mercado Pago
        var paymentResult = await _paymentGateway.CreateTransactionAsync(
            order.Total,
            "COP",
            order.OrderCode
        );

        if (paymentResult.Success && !string.IsNullOrEmpty(paymentResult.PaymentUrl))
        {
            order.SetPaymentInfo(paymentResult.TransactionId ?? "", paymentResult.PaymentUrl);
        }

        // Persistir el pedido
        var createdOrder = await _orderRepository.AddAsync(order);

        return new OrderOperationResponse
        {
            Success = true,
            OrderId = createdOrder.Id,
            OrderCode = createdOrder.OrderCode,
            PaymentUrl = paymentResult.PaymentUrl,
            Message = "Pedido creado exitosamente",
            Order = MapToResponse(createdOrder)
        };
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderCode = order.OrderCode,
            ClienteId = order.ClienteId,
            DomiciliarioId = order.DomiciliarioId,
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
}

/// <summary>
/// Handler para UpdateOrderStatusCommand
/// </summary>
public class UpdateOrderStatusHandler : IRequestHandler<UpdateOrderStatusCommand, OrderOperationResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly INotificationService _notificationService;

    public UpdateOrderStatusHandler(
        IOrderRepository orderRepository,
        INotificationService notificationService)
    {
        _orderRepository = orderRepository;
        _notificationService = notificationService;
    }

    public async Task<OrderOperationResponse> Handle(UpdateOrderStatusCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var order = await _orderRepository.GetByIdAsync(request.Id);
        if (order == null)
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = "Pedido no encontrado"
            };
        }

        // Validar y aplicar la transición de estado usando los métodos del dominio
        try
        {
            if (!Enum.TryParse<OrderStatus>(request.Status, true, out var newStatus))
            {
                return new OrderOperationResponse
                {
                    Success = false,
                    Message = "Estado de pedido inválido"
                };
            }

            // Usar los métodos específicos del dominio para cada transición
            switch (newStatus)
            {
                case OrderStatus.Pagado:
                    order.ConfirmPayment();
                    break;
                case OrderStatus.EnPreparacion:
                    order.StartPreparation();
                    break;
                case OrderStatus.ListoParaEntrega:
                    order.MarkAsReadyForDelivery();
                    break;
                case OrderStatus.EnCamino:
                    order.StartDelivery();
                    break;
                case OrderStatus.Entregado:
                    order.MarkAsDelivered();
                    break;
                case OrderStatus.Cancelado:
                    order.Cancel("Cancelado por el usuario");
                    break;
                default:
                    return new OrderOperationResponse
                    {
                        Success = false,
                        Message = "Transición de estado no válida"
                    };
            }

            await _orderRepository.UpdateAsync(order);

            // Notificar al cliente
            await _notificationService.NotifyOrderStatusChangeAsync(order.Id, newStatus.ToString());

            return new OrderOperationResponse
            {
                Success = true,
                Message = "Estado del pedido actualizado exitosamente",
                Order = MapToResponse(order)
            };
        }
        catch (InvalidOperationException ex)
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderCode = order.OrderCode,
            ClienteId = order.ClienteId,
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
}

/// <summary>
/// Handler para AssignDeliveryPersonCommand
/// </summary>
public class AssignDeliveryPersonHandler : IRequestHandler<AssignDeliveryPersonCommand, OrderOperationResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly INotificationService _notificationService;

    public AssignDeliveryPersonHandler(
        IOrderRepository orderRepository,
        INotificationService notificationService)
    {
        _orderRepository = orderRepository;
        _notificationService = notificationService;
    }

    public async Task<OrderOperationResponse> Handle(AssignDeliveryPersonCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var order = await _orderRepository.GetByIdAsync(request.OrderId);
        if (order == null)
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = "Pedido no encontrado"
            };
        }

        try
        {
            order.AssignDeliveryPerson(request.DeliveryPersonId);
            await _orderRepository.UpdateAsync(order);

            // Notificar al domiciliario
            await _notificationService.NotifyDeliveryPersonAsync(order.Id, order.DeliveryAddress);

            return new OrderOperationResponse
            {
                Success = true,
                Message = "Domiciliario asignado exitosamente",
                Order = MapToResponse(order)
            };
        }
        catch (InvalidOperationException ex)
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderCode = order.OrderCode,
            ClienteId = order.ClienteId,
            DomiciliarioId = order.DomiciliarioId,
            Status = order.Status,
            StatusDescription = order.Status.ToString(),
            Total = order.Total,
            DeliveryAddress = order.DeliveryAddress,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para ConfirmPaymentCommand
/// </summary>
public class ConfirmPaymentHandler : IRequestHandler<ConfirmPaymentCommand, OrderOperationResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IPaymentGatewayService _paymentGateway;

    public ConfirmPaymentHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IPaymentGatewayService paymentGateway)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _paymentGateway = paymentGateway;
    }

    public async Task<OrderOperationResponse> Handle(ConfirmPaymentCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var order = await _orderRepository.GetByIdAsync(request.OrderId);
        if (order == null)
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = "Pedido no encontrado"
            };
        }

        // Verificar estado de la transacción en Mercado Pago
        var paymentStatus = await _paymentGateway.GetTransactionStatusAsync(request.TransactionId);
        if (!paymentStatus.Success || paymentStatus.Status != "APPROVED")
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = "El pago no fue aprobado"
            };
        }

        try
        {
            // Confirmar el pago usando el método del dominio
            order.ConfirmPayment();
            order.SetPaymentInfo(request.TransactionId, order.PaymentUrl ?? "");

            // Descontar stock
            foreach (var item in order.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.DeductStock(item.Quantity);
                    await _productRepository.UpdateAsync(product);
                }
            }

            await _orderRepository.UpdateAsync(order);

            return new OrderOperationResponse
            {
                Success = true,
                Message = "Pago confirmado exitosamente",
                Order = MapToResponse(order)
            };
        }
        catch (InvalidOperationException ex)
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderCode = order.OrderCode,
            ClienteId = order.ClienteId,
            Status = order.Status,
            StatusDescription = order.Status.ToString(),
            Total = order.Total,
            TransactionId = order.TransactionId,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para CancelOrderCommand
/// </summary>
public class CancelOrderHandler : IRequestHandler<CancelOrderCommand, OrderOperationResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public CancelOrderHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    public async Task<OrderOperationResponse> Handle(CancelOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(command.OrderId);
        if (order == null)
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = "Pedido no encontrado"
            };
        }

        try
        {
            // Cancelar el pedido
            order.Cancel(command.Reason ?? "Cancelado por el cliente");

            // Restaurar stock
            foreach (var item in order.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.RestoreStock(item.Quantity);
                    await _productRepository.UpdateAsync(product);
                }
            }

            await _orderRepository.UpdateAsync(order);

            return new OrderOperationResponse
            {
                Success = true,
                Message = "Pedido cancelado exitosamente",
                Order = MapToResponse(order)
            };
        }
        catch (InvalidOperationException ex)
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderCode = order.OrderCode,
            Status = order.Status,
            StatusDescription = order.Status.ToString(),
            UpdatedAt = order.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para CompleteOrderCommand
/// </summary>
public class CompleteOrderHandler : IRequestHandler<CompleteOrderCommand, OrderOperationResponse>
{
    private readonly IOrderRepository _orderRepository;

    public CompleteOrderHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderOperationResponse> Handle(CompleteOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(command.OrderId);
        if (order == null)
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = "Pedido no encontrado"
            };
        }

        try
        {
            order.MarkAsDelivered();
            await _orderRepository.UpdateAsync(order);

            return new OrderOperationResponse
            {
                Success = true,
                Message = "Pedido marcado como entregado",
                Order = MapToResponse(order)
            };
        }
        catch (InvalidOperationException ex)
        {
            return new OrderOperationResponse
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderCode = order.OrderCode,
            Status = order.Status,
            StatusDescription = order.Status.ToString(),
            UpdatedAt = order.UpdatedAt
        };
    }
}
