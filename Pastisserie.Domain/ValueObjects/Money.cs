namespace Pastisserie.Domain.ValueObjects;

/// <summary>
/// Value Object que representa una cantidad de dinero con su moneda.
/// Es inmutable: una vez creado, no puede ser modificado.
/// </summary>
public sealed class Money : IEquatable<Money>
{
    /// <summary>
    /// Monto total en la moneda especificada
    /// </summary>
    public decimal Amount { get; }
    
    /// <summary>
    /// Código de moneda (por defecto COP - Pesos Colombianos)
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Constructor privado para impedir creación directa sin validación
    /// </summary>
    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    /// <summary>
    /// Crea una nueva instancia de Money con validación
    /// </summary>
    /// <param name="amount">Monto a crear</param>
    /// <param name="currency">Código de moneda (default: COP)</param>
    /// <returns>Nueva instancia de Money</returns>
    /// <exception cref="ArgumentException">Si el monto es negativo</exception>
    public static Money Create(decimal amount, string currency = "COP")
    {
        if (amount < 0)
            throw new ArgumentException("El monto no puede ser negativo", nameof(amount));

        return new Money(Math.Round(amount, 2), currency);
    }

    /// <summary>
    /// Crea Money con valor cero
    /// </summary>
    public static Money Zero(string currency = "COP") => new(0, currency);

    /// <summary>
    /// Suma dos cantidades de dinero (debe ser misma moneda)
    /// </summary>
    public Money Add(Money other)
    {
        if (other.Currency != Currency)
            throw new InvalidOperationException("No se pueden sumar monedas diferentes");

        return new Money(Amount + other.Amount, Currency);
    }

    /// <summary>
    /// Resta dos cantidades de dinero (debe ser misma moneda)
    /// </summary>
    public Money Subtract(Money other)
    {
        if (other.Currency != Currency)
            throw new InvalidOperationException("No se pueden restar monedas diferentes");

        return new Money(Amount - other.Amount, Currency);
    }

    /// <summary>
    /// Multiplica el monto por un factor
    /// </summary>
    public Money Multiply(decimal factor)
    {
        return new Money(Amount * factor, Currency);
    }

    /// <summary>
    /// Verifica si el monto es mayor que otro
    /// </summary>
    public bool IsGreaterThan(Money other) => Amount > other.Amount;

    /// <summary>
    /// Verifica si el monto es menor que otro
    /// </summary>
    public bool IsLessThan(Money other) => Amount < other.Amount;

    // Implementación de IEquatable
    public bool Equals(Money? other)
    {
        if (other is null) return false;
        return Amount == other.Amount && Currency == other.Currency;
    }

    public override bool Equals(object? obj) => Equals(obj as Money);

    public override int GetHashCode() => HashCode.Combine(Amount, Currency);

    // Operadores de comparación
    public static bool operator ==(Money? left, Money? right) 
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(Money? left, Money? right) 
        => !(left == right);

    public static bool operator >(Money left, Money right) 
        => left.Amount > right.Amount;

    public static bool operator <(Money left, Money right) 
        => left.Amount < right.Amount;

    public static bool operator >=(Money left, Money right) 
        => left.Amount >= right.Amount;

    public static bool operator <=(Money left, Money right) 
        => left.Amount <= right.Amount;

    // Operadores aritméticos
    public static Money operator +(Money left, Money right) 
        => left.Add(right);

    public static Money operator -(Money left, Money right) 
        => left.Subtract(right);

    public static Money operator *(Money left, decimal right) 
        => left.Multiply(right);

    public override string ToString() => $"{Currency} {Amount:N2}";
}
