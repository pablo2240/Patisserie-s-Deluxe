using MediatR;

namespace Pastisserie.Application.Queries;

/// <summary>
/// Interfaz base para queries que retornan un resultado
/// </summary>
public interface IQuery<out TResponse> : IRequest<TResponse>
{
}

/// <summary>
/// Handler base para queries
/// </summary>
public abstract class QueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    public abstract Task<TResponse> Handle(TQuery query, CancellationToken cancellationToken);
}
