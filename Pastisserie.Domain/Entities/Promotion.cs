namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa una promoción del sistema.
/// </summary>
public class Promotion
{
    public int Id { get; set; }

    /// <summary>Nombre de la promoción</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Descripción de la promoción</summary>
    public string? Description { get; private set; }

    /// <summary>ID del producto afectado por la promoción</summary>
    public int ProductId { get; set; }

    /// <summary>Producto de la promoción</summary>
    public Product? Product { get; private set; }

    /// <summary>Porcentaje de descuento (0-100)</summary>
    public decimal DiscountPercentage { get; private set; }

    /// <summary>Precio especial (si hay precio fijo en lugar de porcentaje)</summary>
    public decimal? SpecialPrice { get; private set; }

    /// <summary>Fecha de inicio de la promoción</summary>
    public DateTime StartDate { get; private set; }

    /// <summary>Fecha de fin de la promoción</summary>
    public DateTime? EndDate { get; private set; }

    /// <summary>Cantidad máxima de compras por usuario</summary>
    public int MaxPurchasesPerUser { get; private set; } = 0; // 0 = ilimitado

    /// <summary>Stock limitado disponible para la promoción</summary>
    public int? LimitedStock { get; private set; }

    /// <summary>Cantidad de stock usado</summary>
    public int UsedStock { get; private set; }

    /// <summary>Indica si la promoción está activa</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Fecha de creación</summary>
    public DateTime CreatedAt { get; private set; }

    // Constructor para EF Core
    private Promotion() { }

    /// <summary>
    /// Crea una nueva promoción
    /// </summary>
    public static Promotion Create(
        string name,
        int productId,
        decimal discountPercentage,
        DateTime startDate,
        DateTime? endDate = null,
        decimal? specialPrice = null,
        int maxPurchasesPerUser = 0,
        int? limitedStock = null,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre de la promoción es requerido", nameof(name));

        if (productId <= 0)
            throw new ArgumentException("ID de producto inválido", nameof(productId));

        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentException("El porcentaje de descuento debe estar entre 0 y 100", nameof(discountPercentage));

        if (startDate == default)
            throw new ArgumentException("La fecha de inicio es requerida", nameof(startDate));

        if (endDate.HasValue && endDate.Value < startDate)
            throw new ArgumentException("La fecha de fin no puede ser anterior a la de inicio");

        return new Promotion
        {
            Name = name.Trim(),
            Description = description?.Trim(),
            ProductId = productId,
            DiscountPercentage = discountPercentage,
            SpecialPrice = specialPrice,
            StartDate = startDate,
            EndDate = endDate,
            MaxPurchasesPerUser = maxPurchasesPerUser,
            LimitedStock = limitedStock,
            UsedStock = 0,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Verifica si la promoción está vigente
    /// </summary>
    public bool IsValid()
    {
        var now = DateTime.UtcNow;
        
        if (!IsActive)
            return false;

        if (now < StartDate)
            return false;

        if (EndDate.HasValue && now > EndDate.Value)
            return false;

        if (LimitedStock.HasValue && UsedStock >= LimitedStock.Value)
            return false;

        return true;
    }

    /// <summary>
    /// Calcula el precio con descuento
    /// </summary>
    public decimal CalculateDiscountedPrice(decimal originalPrice)
    {
        if (SpecialPrice.HasValue)
            return SpecialPrice.Value;

        if (DiscountPercentage <= 0)
            return originalPrice;

        return originalPrice * (1 - (DiscountPercentage / 100));
    }

    /// <summary>
    /// Usa una unidad de la promoción
    /// </summary>
    public void Use()
    {
        if (!IsValid())
            throw new InvalidOperationException("La promoción no está vigente");

        if (LimitedStock.HasValue && UsedStock >= LimitedStock.Value)
            throw new InvalidOperationException("Stock de promoción agotado");

        UsedStock++;
    }

    /// <summary>
    /// Desactiva la promoción
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }

    /// <summary>
    /// Activa la promoción
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }
}
