using MediatR;
using Pastisserie.Application.DTOs.Responses;

namespace Pastisserie.Application.Queries;

/// <summary>
/// Query para obtener un producto por ID
/// </summary>
public class GetProductByIdQuery : IQuery<ProductResponse?>
{
    public GetProductByIdQuery(int productId)
    {
        ProductId = productId;
    }

    public int ProductId { get; }
}

/// <summary>
/// Query para obtener todos los productos
/// </summary>
public class GetAllProductsQuery : IQuery<ProductListResponse>
{
    public GetAllProductsQuery(int pageNumber = 1, int pageSize = 10)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
    }

    public int PageNumber { get; }
    public int PageSize { get; }
}

/// <summary>
/// Query para obtener productos activos
/// </summary>
public class GetActiveProductsQuery : IQuery<ProductListResponse>
{
    public GetActiveProductsQuery(int pageNumber = 1, int pageSize = 10)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
    }

    public int PageNumber { get; }
    public int PageSize { get; }
}

/// <summary>
/// Query para obtener productos por categoría
/// </summary>
public class GetProductsByCategoryQuery : IQuery<ProductListResponse>
{
    public GetProductsByCategoryQuery(int categoryId, int pageNumber = 1, int pageSize = 10)
    {
        CategoryId = categoryId;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }

    public int CategoryId { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
}

/// <summary>
/// Query para buscar productos
/// </summary>
public class SearchProductsQuery : IQuery<ProductListResponse>
{
    public SearchProductsQuery(string searchTerm, int pageNumber = 1, int pageSize = 10)
    {
        SearchTerm = searchTerm;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }

    public string SearchTerm { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
}
