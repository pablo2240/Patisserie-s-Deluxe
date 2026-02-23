using MediatR;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.Application.Commands.Handlers;

/// <summary>
/// Handler para CreateProductCommand
/// </summary>
public class CreateProductHandler : IRequestHandler<CreateProductCommand, ProductOperationResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public CreateProductHandler(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<ProductOperationResponse> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        // Verificar que la categoría existe
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
        if (category == null)
        {
            return new ProductOperationResponse
            {
                Success = false,
                Message = "La categoría especificada no existe"
            };
        }

        // Crear el producto usando el factory method del dominio
        var product = Product.Create(
            request.Name,
            request.Price,
            request.Stock,
            request.CategoryId,
            request.Description,
            request.ImageUrl,
            request.MaxPerOrder,
            request.WeightInGrams,
            request.AllergenInfo
        );

        // Persistir el producto
        var createdProduct = await _productRepository.AddAsync(product);

        return new ProductOperationResponse
        {
            Success = true,
            ProductId = createdProduct.Id,
            Message = "Producto creado exitosamente",
            Product = MapToResponse(createdProduct, category.Name)
        };
    }

    private static ProductResponse MapToResponse(Product product, string categoryName)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            AvailableStock = product.GetAvailableStock(),
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId,
            CategoryName = categoryName,
            IsActive = product.IsActive,
            MaxPerOrder = product.MaxPerOrder,
            WeightInGrams = product.WeightInGrams,
            AllergenInfo = product.AllergenInfo,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para UpdateProductCommand
/// </summary>
public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, ProductOperationResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public UpdateProductHandler(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<ProductOperationResponse> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product == null)
        {
            return new ProductOperationResponse
            {
                Success = false,
                Message = "Producto no encontrado"
            };
        }

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
        if (category == null)
        {
            return new ProductOperationResponse
            {
                Success = false,
                Message = "La categoría especificada no existe"
            };
        }

        product.Update(
            request.Name,
            request.Price,
            request.Description,
            request.ImageUrl,
            request.MaxPerOrder,
            request.WeightInGrams,
            request.AllergenInfo
        );

        await _productRepository.UpdateAsync(product);

        return new ProductOperationResponse
        {
            Success = true,
            Message = "Producto actualizado exitosamente",
            Product = MapToResponse(product, category.Name)
        };
    }

    private static ProductResponse MapToResponse(Product product, string categoryName)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            AvailableStock = product.GetAvailableStock(),
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId,
            CategoryName = categoryName,
            IsActive = product.IsActive,
            MaxPerOrder = product.MaxPerOrder,
            WeightInGrams = product.WeightInGrams,
            AllergenInfo = product.AllergenInfo,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para UpdateProductStockCommand
/// </summary>
public class UpdateProductStockHandler : IRequestHandler<UpdateProductStockCommand, ProductOperationResponse>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductStockHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductOperationResponse> Handle(UpdateProductStockCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product == null)
        {
            return new ProductOperationResponse
            {
                Success = false,
                Message = "Producto no encontrado"
            };
        }

        // Determinar sisumar o restar stock
        if (request.Quantity > 0)
        {
            product.AddStock(request.Quantity);
        }
        else
        {
            product.RestoreStock(Math.Abs(request.Quantity));
        }

        await _productRepository.UpdateAsync(product);

        return new ProductOperationResponse
        {
            Success = true,
            Message = "Stock actualizado exitosamente",
            Product = MapToResponse(product)
        };
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            AvailableStock = product.GetAvailableStock(),
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId,
            IsActive = product.IsActive,
            MaxPerOrder = product.MaxPerOrder,
            WeightInGrams = product.WeightInGrams,
            AllergenInfo = product.AllergenInfo,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para DeactivateProductCommand
/// </summary>
public class DeactivateProductHandler : IRequestHandler<DeactivateProductCommand, ProductOperationResponse>
{
    private readonly IProductRepository _productRepository;

    public DeactivateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductOperationResponse> Handle(DeactivateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(command.ProductId);
        if (product == null)
        {
            return new ProductOperationResponse
            {
                Success = false,
                Message = "Producto no encontrado"
            };
        }

        product.Deactivate();
        await _productRepository.UpdateAsync(product);

        return new ProductOperationResponse
        {
            Success = true,
            Message = "Producto desactivado exitosamente"
        };
    }
}

/// <summary>
/// Handler para ActivateProductCommand
/// </summary>
public class ActivateProductHandler : IRequestHandler<ActivateProductCommand, ProductOperationResponse>
{
    private readonly IProductRepository _productRepository;

    public ActivateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductOperationResponse> Handle(ActivateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(command.ProductId);
        if (product == null)
        {
            return new ProductOperationResponse
            {
                Success = false,
                Message = "Producto no encontrado"
            };
        }

        product.Activate();
        await _productRepository.UpdateAsync(product);

        return new ProductOperationResponse
        {
            Success = true,
            Message = "Producto activado exitosamente"
        };
    }
}

/// <summary>
/// Handler para DeleteProductCommand
/// </summary>
public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, ProductOperationResponse>
{
    private readonly IProductRepository _productRepository;

    public DeleteProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductOperationResponse> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(command.ProductId);
        if (product == null)
        {
            return new ProductOperationResponse
            {
                Success = false,
                Message = "Producto no encontrado"
            };
        }

        await _productRepository.DeleteAsync(command.ProductId);

        return new ProductOperationResponse
        {
            Success = true,
            Message = "Producto eliminado exitosamente"
        };
    }
}
