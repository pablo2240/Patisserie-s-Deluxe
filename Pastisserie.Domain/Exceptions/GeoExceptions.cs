namespace Pastisserie.Domain.Exceptions;

public class InvalidComunaException : DomainException
{
    public int Comuna { get; }
    public string Address { get; }

    public InvalidComunaException(int comuna, string address)
        : base("INVALID_COMUNA", $"La dirección {address} no está en una comuna permitida (11 o 12)")
    {
        Comuna = comuna;
        Address = address;
    }
}

public class OutsideOperatingHoursException : DomainException
{
    public TimeSpan CurrentTime { get; }
    public TimeSpan StartTime { get; }
    public TimeSpan EndTime { get; }

    public OutsideOperatingHoursException(TimeSpan currentTime, TimeSpan startTime, TimeSpan endTime)
        : base("OUTSIDE_OPERATING_HOURS", $"El horario de compras es de {startTime} a {endTime}. Hora actual: {currentTime}")
    {
        CurrentTime = currentTime;
        StartTime = startTime;
        EndTime = endTime;
    }
}
