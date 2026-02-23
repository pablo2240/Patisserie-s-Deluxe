namespace Pastisserie.Domain.Exceptions;

/// <summary>
/// Excepción base para todas las excepciones del dominio
/// </summary>
public abstract class DomainException : Exception
{
    public string Code { get; }

    protected DomainException(string code, string message) : base(message)
    {
        Code = code;
    }
}
