using FluentValidation;
using Pastisserie.Application.DTOs.Requests;

namespace Pastisserie.Application.Validators;

/// <summary>
/// Validador para CreateOrderRequest
/// </summary>
public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.ClienteId)
            .GreaterThan(0).WithMessage("El ID del cliente es requerido");

        RuleFor(x => x.Subtotal)
            .GreaterThan(0).WithMessage("El subtotal debe ser mayor a cero");

        RuleFor(x => x.ShippingCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de envío no puede ser negativo");

        RuleFor(x => x.DistanceKm)
            .GreaterThanOrEqualTo(0).WithMessage("La distancia no puede ser negativa");

        RuleFor(x => x.DeliveryAddress)
            .NotEmpty().WithMessage("La dirección de entrega es requerida")
            .MaximumLength(500).WithMessage("La dirección no puede exceder 500 caracteres");

        RuleFor(x => x.ClientPhone)
            .NotEmpty().WithMessage("El teléfono del cliente es requerido")
            .Matches(@"^\+?[\d\s\-()]+$").WithMessage("El formato del teléfono no es válido")
            .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Las notas no pueden exceder 1000 caracteres");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("El pedido debe tener al menos un producto");

        RuleForEach(x => x.Items).SetValidator(new CreateOrderItemRequestValidator());
    }
}

/// <summary>
/// Validador para CreateOrderItemRequest
/// </summary>
public class CreateOrderItemRequestValidator : AbstractValidator<CreateOrderItemRequest>
{
    public CreateOrderItemRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("El ID del producto es requerido");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero")
            .LessThanOrEqualTo(100).WithMessage("La cantidad no puede exceder 100 unidades");

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0).WithMessage("El precio unitario debe ser mayor a cero");

        RuleFor(x => x.Subtotal)
            .GreaterThan(0).WithMessage("El subtotal debe ser mayor a cero");
    }
}

/// <summary>
/// Validador para UpdateOrderStatusRequest
/// </summary>
public class UpdateOrderStatusRequestValidator : AbstractValidator<UpdateOrderStatusRequest>
{
    public UpdateOrderStatusRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID del pedido debe ser mayor a cero");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estado es requerido")
            .IsInEnum().WithMessage("El estado especificado no es válido");
    }
}

/// <summary>
/// Validador para AssignDeliveryPersonRequest
/// </summary>
public class AssignDeliveryPersonRequestValidator : AbstractValidator<AssignDeliveryPersonRequest>
{
    public AssignDeliveryPersonRequestValidator()
    {
        RuleFor(x => x.OrderId)
            .GreaterThan(0).WithMessage("El ID del pedido debe ser mayor a cero");

        RuleFor(x => x.DeliveryPersonId)
            .GreaterThan(0).WithMessage("El ID del domiciliario es requerido");
    }
}

/// <summary>
/// Validador para ConfirmPaymentRequest
/// </summary>
public class ConfirmPaymentRequestValidator : AbstractValidator<ConfirmPaymentRequest>
{
    public ConfirmPaymentRequestValidator()
    {
        RuleFor(x => x.OrderId)
            .GreaterThan(0).WithMessage("El ID del pedido debe ser mayor a cero");

        RuleFor(x => x.TransactionId)
            .NotEmpty().WithMessage("El ID de transacción es requerido")
            .MaximumLength(100).WithMessage("El ID de transacción no puede exceder 100 caracteres");
    }
}
