using Pastisserie.Domain.ValueObjects;

namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa una dirección de entrega.
/// Cada usuario tiene EXACTAMENTE una dirección (Regla RG-03).
/// </summary>
public class Address
{
    public int Id { get; set; }

    /// <summary>ID del usuario propietario de esta dirección</summary>
    public int UserId { get; set; }

    /// <summary>Dirección textual (calle, número, apartamento, etc.)</summary>
    public string AddressLine { get; private set; } = string.Empty;

    /// <summary>ID del barrio al que pertenece</summary>
    public int BarrioId { get; set; }

    /// <summary>Barrio asociado</summary>
    public Barrio? Barrio { get; private set; }

    /// <summary>Latitud de la dirección</summary>
    public double Latitude { get; private set; }

    /// <summary>Longitud de la dirección</summary>
    public double Longitude { get; private set; }

    /// <summary>Indica si es la dirección principal/activa</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Fecha de creación</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Fecha de última actualización</summary>
    public DateTime? UpdatedAt { get; private set; }

    // Navegación
    public User? User { get; private set; }

    // Constructor para EF Core
    private Address() { }

    /// <summary>
    /// Crea una nueva dirección
    /// </summary>
    public static Address Create(int userId, string addressLine, int barrioId, double latitude, double longitude)
    {
        if (string.IsNullOrWhiteSpace(addressLine))
            throw new ArgumentException("La dirección es requerida", nameof(addressLine));

        if (barrioId <= 0)
            throw new ArgumentException("El barrio es requerido", nameof(barrioId));

        // Validar coordenadas
        var coordinates = Coordinates.Create(latitude, longitude);

        return new Address
        {
            UserId = userId,
            AddressLine = addressLine.Trim(),
            BarrioId = barrioId,
            Latitude = latitude,
            Longitude = longitude,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Actualiza la dirección
    /// </summary>
    public void Update(string addressLine, int barrioId, double latitude, double longitude)
    {
        if (string.IsNullOrWhiteSpace(addressLine))
            throw new ArgumentException("La dirección es requerida", nameof(addressLine));

        // Validar coordenadas
        Coordinates.Create(latitude, longitude);

        AddressLine = addressLine.Trim();
        BarrioId = barrioId;
        Latitude = latitude;
        Longitude = longitude;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Obtiene las coordenadas como Value Object
    /// </summary>
    public Coordinates GetCoordinates()
        => Coordinates.CreateUnsafe(Latitude, Longitude);

    /// <summary>
    /// Desactiva la dirección
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Verifica si la dirección está en una comuna permitida (11 o 12)
    /// </summary>
    public bool IsInAllowedComuna()
        => Barrio != null && (Barrio.Comuna == 11 || Barrio.Comuna == 12);
}
