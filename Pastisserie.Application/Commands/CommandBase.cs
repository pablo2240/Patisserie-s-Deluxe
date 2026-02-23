using MediatR;

namespace Pastisserie.Application.Commands;

/// <summary>
/// Interfaz base para comandos que retornan un resultado
/// </summary>
public interface ICommand<out TResponse> : IRequest<TResponse>
{
}

/// <summary>
/// Interfaz base para comandos que no retornan resultado (void)
/// </summary>
public interface ICommand : IRequest<Unit>
{
}

/// <summary>
/// Handler base para comandos
/// </summary>
public abstract class CommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    public abstract Task<TResponse> Handle(TCommand command, CancellationToken cancellationToken);
}

/// <summary>
/// Handler base para comandos sin respuesta
/// </summary>
public abstract class CommandHandler<TCommand> : IRequestHandler<TCommand, Unit>
    where TCommand : ICommand
{
    public abstract Task<Unit> Handle(TCommand command, CancellationToken cancellationToken);
}
