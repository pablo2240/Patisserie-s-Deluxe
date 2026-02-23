using Pastisserie.Domain.ValueObjects;

namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa un producto del catálogo.
/// </summary>
public class Product
{
    public int Id { get; set; }

    /// <summary>Nombre del producto</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Descripción del producto</summary>
    public string? Description { get; private set; }

    /// <summary>Precio unitario actual</summary>
    public decimal Price { get; private set; }

    /// <summary>Stock disponible actual</summary>
    public int Stock { get; private set; }

    /// <summary>Stock reservado temporalmente (en carrito)</summary>
    public int ReservedStock { get; private set; }

    /// <summary>URL de imagen del producto</summary>
    public string? ImageUrl { get; private set; }

    /// <summary>ID de la categoría a la que pertenece</summary>
    public int CategoryId { get; set; }

    /// <summary>Categoría del producto</summary>
    public Category? Category { get; private set; }

    /// <summary>Indica si el producto está activo en el catálogo</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Cantidad máxima por pedido para este producto</summary>
    public int MaxPerOrder { get; private set; } = 10;

    /// <summary>Peso del producto en gramos</summary>
    public decimal? WeightInGrams { get; private set; }

    /// <summary>Información de alergenos</summary>
    public string? AllergenInfo { get; private set; }

    /// <summary>Fecha de creación</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Fecha de última actualización</summary>
    public DateTime? UpdatedAt { get; private set; }

    // Navegación
    public ICollection<OrderItem> OrderItems { get; private set; } = new List<OrderItem>();
    public ICollection<Review> Reviews { get; private set; } = new List<Review>();
    public ICollection<Promotion> Promotions { get; private set; } = new List<Promotion>();
    public ICollection<CartReservation> CartReservations { get; private set; } = new List<CartReservation>();

    // Constructor para EF Core
    private Product() { }

    /// <summary>
    /// Crea un nuevo producto
    /// </summary>
    public static Product Create(
        string name,
        decimal price,
        int stock,
        int categoryId,
        string? description = null,
        string? imageUrl = null,
        int maxPerOrder = 10,
        decimal? weightInGrams = null,
        string? allergenInfo = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del producto es requerido", nameof(name));

        if (price <= 0)
            throw new ArgumentException("El precio debe ser mayor a cero", nameof(price));

        if (stock < 0)
            throw new ArgumentException("El stock no puede ser negativo", nameof(stock));

        return new Product
        {
            Name = name.Trim(),
            Description = description?.Trim(),
            Price = price,
            Stock = stock,
            ReservedStock = 0,
            ImageUrl = imageUrl?.Trim(),
            CategoryId = categoryId,
            MaxPerOrder = maxPerOrder,
            WeightInGrams = weightInGrams,
            AllergenInfo = allergenInfo?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Actualiza la información del producto
    /// </summary>
    public void Update(
        string name,
        decimal price,
        string? description,
        string? imageUrl,
        int maxPerOrder,
        decimal? weightInGrams,
        string? allergenInfo)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del producto es requerido", nameof(name));

        if (price <= 0)
            throw new ArgumentException("El precio debe ser mayor a cero", nameof(price));

        Name = name.Trim();
        Description = description?.Trim();
        Price = price;
        ImageUrl = imageUrl?.Trim();
        MaxPerOrder = maxPerOrder;
        WeightInGrams = weightInGrams;
        AllergenInfo = allergenInfo?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Actualiza el precio del producto
    /// </summary>
    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice <= 0)
            throw new ArgumentException("El precio debe ser mayor a cero", nameof(newPrice));

        Price = newPrice;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Resuelve stock para un pedido (cuando se confirma el pago)
    /// </summary>
    public void DeductStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

        var availableStock = GetAvailableStock();
        if (availableStock < quantity)
            throw new InvalidOperationException($"Stock insuficiente. Disponible: {availableStock}");

        Stock -= quantity;
        ReservedStock = Math.Max(0, ReservedStock - quantity);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Restaura stock (cuando se cancela un pedido)
    /// </summary>
    public void RestoreStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

        Stock += quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reserva stock temporalmente (al agregar al carrito)
    /// </summary>
    public void ReserveStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

        var availableStock = GetAvailableStock();
        if (availableStock < quantity)
            throw new InvalidOperationException($"No hay stock disponible. Disponible: {availableStock}");

        ReservedStock += quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Libera stock reservado (cuando expira el carrito)
    /// </summary>
    public void ReleaseReservedStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

        ReservedStock = Math.Max(0, ReservedStock - quantity);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Repone stock (para administradores)
    /// </summary>
    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(quantity));

        Stock += quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Obtiene el stock disponible (stock real menos reservado)
    /// </summary>
    public int GetAvailableStock() => Math.Max(0, Stock - ReservedStock);

    /// <summary>
    /// Verifica si hay stock disponible para una cantidad
    /// </summary>
    public bool HasStock(int quantity) => GetAvailableStock() >= quantity;

    /// <summary>
    /// Desactiva el producto
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activa el producto
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Verifica si el producto está agotado
    /// </summary>
    public bool IsOutOfStock() => Stock <= 0;
}
