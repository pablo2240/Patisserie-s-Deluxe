namespace Pastisserie.Domain.ValueObjects;

/// <summary>
/// Value Object que representa coordenadas geográficas (latitud y longitud).
/// Es inmutable y valida que los valores estén dentro de rangos válidos.
/// </summary>
public sealed class Coordinates : IEquatable<Coordinates>
{
    /// <summary>
    /// Latitud (-90 a 90 grados)
    /// </summary>
    public double Latitude { get; }

    /// <summary>
    /// Longitud (-180 a 180 grados)
    /// </summary>
    public double Longitude { get; }

    /// <summary>
    /// Constructor privado para impedir creación directa sin validación
    /// </summary>
    private Coordinates(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    /// Crea una nueva instancia de Coordinates con validación
    /// </summary>
    /// <param name="latitude">Latitud (-90 a 90)</param>
    /// <param name="longitude">Longitud (-180 a 180)</param>
    /// <returns>Nueva instancia de Coordinates</returns>
    /// <exception cref="ArgumentException">Si las coordenadas son inválidas</exception>
    public static Coordinates Create(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentException("Latitud inválida. Debe estar entre -90 y 90 grados", nameof(latitude));

        if (longitude < -180 || longitude > 180)
            throw new ArgumentException("Longitud inválida. Debe estar entre -180 y 180 grados", nameof(longitude));

        return new Coordinates(latitude, longitude);
    }

    /// <summary>
    /// Crea coordenadas sin validación (para casos donde ya se validó)
    /// </summary>
    public static Coordinates CreateUnsafe(double latitude, double longitude)
        => new(latitude, longitude);

    /// <summary>
    /// Calcula la distancia en kilómetros a otra coordenada usando la fórmula de Haversine
    /// </summary>
    /// <param name="destination">Coordenada de destino</param>
    /// <returns>Distancia en kilómetros</returns>
    public double CalculateDistanceTo(Coordinates destination)
    {
        const double earthRadiusKm = 6371.0;

        var lat1Rad = Latitude * Math.PI / 180;
        var lat2Rad = destination.Latitude * Math.PI / 180;
        var deltaLat = (destination.Latitude - Latitude) * Math.PI / 180;
        var deltaLon = (destination.Longitude - Longitude) * Math.PI / 180;

        var a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                 Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                 Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return earthRadiusKm * c;
    }

    /// <summary>
    /// Verifica si las coordenadas están dentro de un radio dado de otra coordenada
    /// </summary>
    /// <param name="center">Centro del círculo</param>
    /// <param name="radiusKm">Radio en kilómetros</param>
    /// <returns>True si está dentro del radio</returns>
    public bool IsWithinRadius(Coordinates center, double radiusKm)
    {
        return CalculateDistanceTo(center) <= radiusKm;
    }

    // Implementación de IEquatable
    public bool Equals(Coordinates? other)
    {
        if (other is null) return false;
        return Latitude == other.Latitude && Longitude == other.Longitude;
    }

    public override bool Equals(object? obj) => Equals(obj as Coordinates);

    public override int GetHashCode() => HashCode.Combine(Latitude, Longitude);

    public static bool operator ==(Coordinates? left, Coordinates? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(Coordinates? left, Coordinates? right)
        => !(left == right);

    public override string ToString() => $"{Latitude:F6}, {Longitude:F6}";
}
