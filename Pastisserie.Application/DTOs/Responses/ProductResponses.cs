namespace Pastisserie.Application.DTOs.Responses;

/// <summary>
/// Response para información de producto
/// </summary>
public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int AvailableStock { get; set; }
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public bool IsActive { get; set; }
    public int MaxPerOrder { get; set; }
    public decimal? WeightInGrams { get; set; }
    public string? AllergenInfo { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Response para lista de productos con paginación
/// </summary>
public class ProductListResponse
{
    public List<ProductResponse> Products { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

/// <summary>
/// Response para resultado de operación de producto
/// </summary>
public class ProductOperationResponse
{
    public bool Success { get; set; }
    public int? ProductId { get; set; }
    public string? Message { get; set; }
    public ProductResponse? Product { get; set; }
}
