namespace Pastisserie.Application.DTOs.Requests;

/// <summary>
/// Request para crear un nuevo producto
/// </summary>
public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public string? ImageUrl { get; set; }
    public int MaxPerOrder { get; set; } = 10;
    public decimal? WeightInGrams { get; set; }
    public string? AllergenInfo { get; set; }
}

/// <summary>
/// Request para actualizar un producto existente
/// </summary>
public class UpdateProductRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public string? ImageUrl { get; set; }
    public int MaxPerOrder { get; set; } = 10;
    public decimal? WeightInGrams { get; set; }
    public string? AllergenInfo { get; set; }
}

/// <summary>
/// Request para actualizar el stock de un producto
/// </summary>
public class UpdateProductStockRequest
{
    public int Id { get; set; }
    public int Quantity { get; set; }
}
