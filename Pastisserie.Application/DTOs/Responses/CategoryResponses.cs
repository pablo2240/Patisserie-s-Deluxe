namespace Pastisserie.Application.DTOs.Responses;

/// <summary>
/// Response para información de categoría
/// </summary>
public class CategoryResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Response para lista de categorías
/// </summary>
public class CategoryListResponse
{
    public List<CategoryResponse> Categories { get; set; } = new();
    public int TotalCount { get; set; }
}

/// <summary>
/// Response para resultado de operación de categoría
/// </summary>
public class CategoryOperationResponse
{
    public bool Success { get; set; }
    public int? CategoryId { get; set; }
    public string? Message { get; set; }
    public CategoryResponse? Category { get; set; }
}
