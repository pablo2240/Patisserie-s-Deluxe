using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pastisserie.Infrastructure.Persistence;

namespace Pastisserie.Infrastructure;

/// <summary>
/// Factory para crear DbContext durante el tiempo de diseño (design-time).
/// Necesario para que las herramientas de EF Core (migrations, scaffold, etc.) funcionen.
/// </summary>
public class DesignTimePastisserieDbContextFactory : IDesignTimeDbContextFactory<PastisserieDbContext>
{
    /// <summary>
    /// Crea una instancia del DbContext para herramientas de diseño.
    /// Este método se ejecuta cuando se ejecutan comandos como:
    /// - dotnet ef migrations add
    /// - dotnet ef database update
    /// - dotnet ef dbcontext scaffold
    /// 
    /// La cadena de conexión se puede configurar mediante:
    /// 1. Variable de entorno: ConnectionStrings__DefaultConnection
    /// 2. appsettings.json en el directorio de ejecución
    /// </summary>
    public PastisserieDbContext CreateDbContext(string[] args)
    {
        // Configurar el builder para las opciones
        var optionsBuilder = new DbContextOptionsBuilder<PastisserieDbContext>();

        // Intentar obtener la cadena de conexión desde variables de entorno
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

        // Si no hay variable de entorno, usar valor por defecto para desarrollo
        if (string.IsNullOrEmpty(connectionString))
        {
            // Valor por defecto para LocalDB
            connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=PastisserieDB;Trusted_Connection=true;TrustServerCertificate=true;";
        }

        // Determinar el entorno de ejecución
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        // Configurar SQL Server
        optionsBuilder.UseSqlServer(
            connectionString,
            sqlServerOptions =>
            {
                sqlServerOptions.CommandTimeout(30);
            });

        // Habilitar logging detallado en desarrollo
        if (environment == "Development")
        {
            optionsBuilder.EnableSensitiveDataLogging();
            optionsBuilder.EnableDetailedErrors();
        }

        return new PastisserieDbContext(optionsBuilder.Options);
    }
}
