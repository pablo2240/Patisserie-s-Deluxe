namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa una categoría de productos.
/// Ejemplos: Tortas, Postres, Bebidas, Panadería, etc.
/// </summary>
public class Category
{
    public int Id { get; set; }

    /// <summary>Nombre de la categoría</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Descripción de la categoría</summary>
    public string? Description { get; private set; }

    /// <summary>URL de la imagen de la categoría</summary>
    public string? ImageUrl { get; private set; }

    /// <summary>Orden de visualización en el catálogo</summary>
    public int DisplayOrder { get; private set; }

    /// <summary>Indica si la categoría está activa</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Fecha de creación</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Fecha de última actualización</summary>
    public DateTime? UpdatedAt { get; private set; }

    // Navegación
    public ICollection<Product> Products { get; private set; } = new List<Product>();

    // Constructor para EF Core
    private Category() { }

    /// <summary>
    /// Crea una nueva categoría
    /// </summary>
    public static Category Create(string name, string? description = null, string? imageUrl = null, int displayOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre de la categoría es requerido", nameof(name));

        return new Category
        {
            Name = name.Trim(),
            Description = description?.Trim(),
            ImageUrl = imageUrl?.Trim(),
            DisplayOrder = displayOrder,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Actualiza la información de la categoría
    /// </summary>
    public void Update(string name, string? description, string? imageUrl, int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre de la categoría es requerido", nameof(name));

        Name = name.Trim();
        Description = description?.Trim();
        ImageUrl = imageUrl?.Trim();
        DisplayOrder = displayOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Desactiva la categoría
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activa la categoría
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Verifica si la categoría tiene productos
    /// </summary>
    public bool HasProducts() => Products.Any();

    /// <summary>
    /// Cantidad de productos en la categoría
    /// </summary>
    public int ProductCount => Products.Count(p => p.IsActive);
}
