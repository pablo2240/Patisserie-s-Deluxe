using MediatR;
using Pastisserie.Application.DTOs.Requests;
using Pastisserie.Application.DTOs.Responses;

namespace Pastisserie.Application.Commands;

/// <summary>
/// Comando para crear un nuevo pedido
/// </summary>
public class CreateOrderCommand : ICommand<OrderOperationResponse>
{
    public CreateOrderCommand(CreateOrderRequest request)
    {
        Request = request;
    }

    public CreateOrderRequest Request { get; }
}

/// <summary>
/// Comando para actualizar el estado de un pedido
/// </summary>
public class UpdateOrderStatusCommand : ICommand<OrderOperationResponse>
{
    public UpdateOrderStatusCommand(UpdateOrderStatusRequest request)
    {
        Request = request;
    }

    public UpdateOrderStatusRequest Request { get; }
}

/// <summary>
/// Comando para asignar un domiciliario a un pedido
/// </summary>
public class AssignDeliveryPersonCommand : ICommand<OrderOperationResponse>
{
    public AssignDeliveryPersonCommand(AssignDeliveryPersonRequest request)
    {
        Request = request;
    }

    public AssignDeliveryPersonRequest Request { get; }
}

/// <summary>
/// Comando para confirmar el pago de un pedido
/// </summary>
public class ConfirmPaymentCommand : ICommand<OrderOperationResponse>
{
    public ConfirmPaymentCommand(ConfirmPaymentRequest request)
    {
        Request = request;
    }

    public ConfirmPaymentRequest Request { get; }
}

/// <summary>
/// Comando para cancelar un pedido
/// </summary>
public class CancelOrderCommand : ICommand<OrderOperationResponse>
{
    public CancelOrderCommand(int orderId, string reason)
    {
        OrderId = orderId;
        Reason = reason;
    }

    public int OrderId { get; }
    public string Reason { get; }
}

/// <summary>
/// Comando para completar un pedido (entregado)
/// </summary>
public class CompleteOrderCommand : ICommand<OrderOperationResponse>
{
    public CompleteOrderCommand(int orderId)
    {
        OrderId = orderId;
    }

    public int OrderId { get; }
}
