using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Pastisserie.Application.Validators;

namespace Pastisserie.Application;

/// <summary>
/// Extensiones para configurar la inyección de dependencias de la capa Application
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Agrega los servicios de la capa Application al contenedor de DI
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registrar MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        // Registrar validadores de FluentValidation
        services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();

        return services;
    }
}
