using MediatR;
using Pastisserie.Application.DTOs.Requests;
using Pastisserie.Application.DTOs.Responses;

namespace Pastisserie.Application.Commands;

/// <summary>
/// Comando para crear un nuevo producto
/// </summary>
public class CreateProductCommand : ICommand<ProductOperationResponse>
{
    public CreateProductCommand(CreateProductRequest request)
    {
        Request = request;
    }

    public CreateProductRequest Request { get; }
}

/// <summary>
/// Comando para actualizar un producto existente
/// </summary>
public class UpdateProductCommand : ICommand<ProductOperationResponse>
{
    public UpdateProductCommand(UpdateProductRequest request)
    {
        Request = request;
    }

    public UpdateProductRequest Request { get; }
}

/// <summary>
/// Comando para actualizar el stock de un producto
/// </summary>
public class UpdateProductStockCommand : ICommand<ProductOperationResponse>
{
    public UpdateProductStockCommand(UpdateProductStockRequest request)
    {
        Request = request;
    }

    public UpdateProductStockRequest Request { get; }
}

/// <summary>
/// Comando para desactivar un producto
/// </summary>
public class DeactivateProductCommand : ICommand<ProductOperationResponse>
{
    public DeactivateProductCommand(int productId)
    {
        ProductId = productId;
    }

    public int ProductId { get; }
}

/// <summary>
/// Comando para activar un producto
/// </summary>
public class ActivateProductCommand : ICommand<ProductOperationResponse>
{
    public ActivateProductCommand(int productId)
    {
        ProductId = productId;
    }

    public int ProductId { get; }
}

/// <summary>
/// Comando para eliminar un producto
/// </summary>
public class DeleteProductCommand : ICommand<ProductOperationResponse>
{
    public DeleteProductCommand(int productId)
    {
        ProductId = productId;
    }

    public int ProductId { get; }
}
