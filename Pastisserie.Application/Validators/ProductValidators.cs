using FluentValidation;
using Pastisserie.Application.DTOs.Requests;

namespace Pastisserie.Application.Validators;

/// <summary>
/// Validador para CreateProductRequest
/// </summary>
public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del producto es requerido")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("La descripción no puede exceder 1000 caracteres");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a cero")
            .LessThanOrEqualTo(999999.99m).WithMessage("El precio no puede exceder 999,999.99");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("La categoría es requerida");

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).WithMessage("La URL de la imagen no puede exceder 500 caracteres")
            .Must(url => string.IsNullOrEmpty(url) || Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("La URL de la imagen debe ser una URL válida");

        RuleFor(x => x.MaxPerOrder)
            .GreaterThan(0).WithMessage("La cantidad máxima por pedido debe ser mayor a cero")
            .LessThanOrEqualTo(100).WithMessage("La cantidad máxima por pedido no puede exceder 100");

        RuleFor(x => x.WeightInGrams)
            .GreaterThan(0).WithMessage("El peso debe ser mayor a cero")
            .When(x => x.WeightInGrams.HasValue);

        RuleFor(x => x.AllergenInfo)
            .MaximumLength(500).WithMessage("La información de alérgenos no puede exceder 500 caracteres");
    }
}

/// <summary>
/// Validador para UpdateProductRequest
/// </summary>
public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID del producto debe ser mayor a cero");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del producto es requerido")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("La descripción no puede exceder 1000 caracteres");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a cero")
            .LessThanOrEqualTo(999999.99m).WithMessage("El precio no puede exceder 999,999.99");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("La categoría es requerida");

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).WithMessage("La URL de la imagen no puede exceder 500 caracteres")
            .Must(url => string.IsNullOrEmpty(url) || Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("La URL de la imagen debe ser una URL válida");

        RuleFor(x => x.MaxPerOrder)
            .GreaterThan(0).WithMessage("La cantidad máxima por pedido debe ser mayor a cero")
            .LessThanOrEqualTo(100).WithMessage("La cantidad máxima por pedido no puede exceder 100");

        RuleFor(x => x.WeightInGrams)
            .GreaterThan(0).WithMessage("El peso debe ser mayor a cero")
            .When(x => x.WeightInGrams.HasValue);

        RuleFor(x => x.AllergenInfo)
            .MaximumLength(500).WithMessage("La información de alérgenos no puede exceder 500 caracteres");
    }
}

/// <summary>
/// Validador para UpdateProductStockRequest
/// </summary>
public class UpdateProductStockRequestValidator : AbstractValidator<UpdateProductStockRequest>
{
    public UpdateProductStockRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID del producto debe ser mayor a cero");

        RuleFor(x => x.Quantity)
            .NotEqual(0).WithMessage("La cantidad no puede ser cero");
    }
}
