namespace Pastisserie.Domain.Entities;

/// <summary>
/// Entidad que representa un barrio de Medellín.
/// Se usa para validar la restricción geográfica (solo Comuna 11 y 12).
/// </summary>
public class Barrio
{
    public int Id { get; set; }

    /// <summary>Nombre del barrio</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Número de comuna (11 = Laureles-Estadio, 12 = La América)</summary>
    public int Comuna { get; private set; }

    /// <summary>Descripción adicional del barrio</summary>
    public string? Description { get; private set; }

    /// <summary>Indica si el barrio está activo para entregas</summary>
    public bool IsActive { get; private set; } = true;

    // Navegación
    public ICollection<Address> Addresses { get; private set; } = new List<Address>();

    // Constructor para EF Core
    private Barrio() { }

    /// <summary>
    /// Crea un nuevo barrio
    /// </summary>
    public static Barrio Create(string name, int comuna, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del barrio es requerido", nameof(name));

        if (comuna < 1 || comuna > 16)
            throw new ArgumentException("El número de comuna debe estar entre 1 y 16", nameof(comuna));

        return new Barrio
        {
            Name = name.Trim(),
            Comuna = comuna,
            Description = description?.Trim(),
            IsActive = true
        };
    }

    /// <summary>
    /// Verifica si el barrio está en una comuna permitida (11 o 12)
    /// </summary>
    public bool IsInAllowedComuna()
        => Comuna == 11 || Comuna == 12;

    /// <summary>
    /// Desactiva el barrio
    /// </summary>
    public void Deactivate()
        => IsActive = false;

    /// <summary>
    /// Activa el barrio
    /// </summary>
    public void Activate()
        => IsActive = true;
}
