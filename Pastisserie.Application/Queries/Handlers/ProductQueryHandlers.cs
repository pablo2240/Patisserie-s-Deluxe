using MediatR;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.Application.Queries.Handlers;

/// <summary>
/// Handler para GetProductByIdQuery
/// </summary>
public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductResponse?>
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductResponse?> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(query.ProductId);
        return product == null ? null : MapToResponse(product);
    }

    private static ProductResponse MapToResponse(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        Stock = product.Stock,
        AvailableStock = product.GetAvailableStock(),
        ImageUrl = product.ImageUrl,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name,
        IsActive = product.IsActive,
        MaxPerOrder = product.MaxPerOrder,
        WeightInGrams = product.WeightInGrams,
        AllergenInfo = product.AllergenInfo,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };
}

/// <summary>
/// Handler para GetAllProductsQuery
/// </summary>
public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, ProductListResponse>
{
    private readonly IProductRepository _productRepository;

    public GetAllProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductListResponse> Handle(GetAllProductsQuery query, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync();
        var productList = products.ToList();
        
        var pagedProducts = productList
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MapToResponse)
            .ToList();

        return new ProductListResponse
        {
            Products = pagedProducts,
            TotalCount = productList.Count,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    private static ProductResponse MapToResponse(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        Stock = product.Stock,
        AvailableStock = product.GetAvailableStock(),
        ImageUrl = product.ImageUrl,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name,
        IsActive = product.IsActive,
        MaxPerOrder = product.MaxPerOrder,
        WeightInGrams = product.WeightInGrams,
        AllergenInfo = product.AllergenInfo,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };
}

/// <summary>
/// Handler para GetActiveProductsQuery
/// </summary>
public class GetActiveProductsHandler : IRequestHandler<GetActiveProductsQuery, ProductListResponse>
{
    private readonly IProductRepository _productRepository;

    public GetActiveProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductListResponse> Handle(GetActiveProductsQuery query, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetActiveAsync();
        var productList = products.ToList();
        
        var pagedProducts = productList
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MapToResponse)
            .ToList();

        return new ProductListResponse
        {
            Products = pagedProducts,
            TotalCount = productList.Count,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    private static ProductResponse MapToResponse(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        Stock = product.Stock,
        AvailableStock = product.GetAvailableStock(),
        ImageUrl = product.ImageUrl,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name,
        IsActive = product.IsActive,
        MaxPerOrder = product.MaxPerOrder,
        WeightInGrams = product.WeightInGrams,
        AllergenInfo = product.AllergenInfo,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };
}

/// <summary>
/// Handler para GetProductsByCategoryQuery
/// </summary>
public class GetProductsByCategoryHandler : IRequestHandler<GetProductsByCategoryQuery, ProductListResponse>
{
    private readonly IProductRepository _productRepository;

    public GetProductsByCategoryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductListResponse> Handle(GetProductsByCategoryQuery query, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetByCategoryAsync(query.CategoryId);
        var productList = products.ToList();
        
        var pagedProducts = productList
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MapToResponse)
            .ToList();

        return new ProductListResponse
        {
            Products = pagedProducts,
            TotalCount = productList.Count,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    private static ProductResponse MapToResponse(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        Stock = product.Stock,
        AvailableStock = product.GetAvailableStock(),
        ImageUrl = product.ImageUrl,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name,
        IsActive = product.IsActive,
        MaxPerOrder = product.MaxPerOrder,
        WeightInGrams = product.WeightInGrams,
        AllergenInfo = product.AllergenInfo,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };
}

/// <summary>
/// Handler para SearchProductsQuery
/// </summary>
public class SearchProductsHandler : IRequestHandler<SearchProductsQuery, ProductListResponse>
{
    private readonly IProductRepository _productRepository;

    public SearchProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductListResponse> Handle(SearchProductsQuery query, CancellationToken cancellationToken)
    {
        var products = await _productRepository.SearchAsync(query.SearchTerm);
        var productList = products.ToList();
        
        var pagedProducts = productList
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MapToResponse)
            .ToList();

        return new ProductListResponse
        {
            Products = pagedProducts,
            TotalCount = productList.Count,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    private static ProductResponse MapToResponse(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        Stock = product.Stock,
        AvailableStock = product.GetAvailableStock(),
        ImageUrl = product.ImageUrl,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name,
        IsActive = product.IsActive,
        MaxPerOrder = product.MaxPerOrder,
        WeightInGrams = product.WeightInGrams,
        AllergenInfo = product.AllergenInfo,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };
}
