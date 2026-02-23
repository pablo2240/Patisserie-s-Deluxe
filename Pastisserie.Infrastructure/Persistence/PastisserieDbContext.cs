using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;

namespace Pastisserie.Infrastructure.Persistence;

/// <summary>
/// DbContext principal de Entity Framework Core para PastisserieAPI.
/// Configurado para SQL Server con todas las entidades del dominio.
/// </summary>
public class PastisserieDbContext : DbContext
{
    /// <summary>
    /// Constructor para inyección de dependencias
    /// </summary>
    public PastisserieDbContext(DbContextOptions<PastisserieDbContext> options) 
        : base(options)
    {
    }

    // DbSets para todas las entidades del dominio
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStateHistory> OrderStateHistories => Set<OrderStateHistory>();
    public DbSet<OrderReport> OrderReports => Set<OrderReport>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Barrio> Barrios => Set<Barrio>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<CartReservation> CartReservations => Set<CartReservation>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Payment> Payments => Set<Payment>();

    /// <summary>
    /// Configuración del modelo usando Fluent API
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de convenciones globales
        ConfigureGlobalConventions(modelBuilder);

        // Aplicar configuraciones de cada entidad
        modelBuilder.ApplyConfiguration(new Configurations.CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ProductConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.UserConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.OrderConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.OrderItemConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.OrderStateHistoryConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.OrderReportConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.InvoiceConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.AddressConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.BarrioConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ReviewConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.PromotionConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.CartReservationConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.NotificationConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.PaymentConfiguration());
    }

    /// <summary>
    /// Configura convenciones globales para todas las entidades
    /// </summary>
    private void ConfigureGlobalConventions(ModelBuilder modelBuilder)
    {
        // Configurar DateTime para usar UTC
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var dateTimeProperties = entityType.ClrType.GetProperties()
                .Where(p => p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(DateTime?));

            foreach (var property in dateTimeProperties)
            {
                if (property.Name == "CreatedAt" || property.Name == "UpdatedAt" || 
                    property.Name == "ChangedAt" || property.Name == "GeneratedAt" ||
                    property.Name == "ReservedAt" || property.Name == "ExpiresAt" ||
                    property.Name == "ReadAt" || property.Name == "SentAt" || 
                    property.Name == "ResolvedAt" || property.Name == "StartDate" ||
                    property.Name == "EndDate")
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(property.Name)
                        .HasConversion<DateTimeConverter>();
                }
            }
        }
    }

    /// <summary>
    /// Override para agregar lógica antes de guardar cambios
    /// </summary>
    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    /// <summary>
    /// Override para agregar lógica antes de guardar cambios de forma asíncrona
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Actualiza automáticamente las propiedades de timestamp
    /// </summary>
    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is Entity && e.State is EntityState.Added or EntityState.Modified);

        foreach (var entry in entries)
        {
            var entity = (Entity)entry.Entity;
            
            if (entry.State == EntityState.Added)
            {
                entity.GetType().GetProperty("CreatedAt")?.SetValue(entity, DateTime.UtcNow);
            }

            if (entry.State == EntityState.Modified)
            {
                entity.GetType().GetProperty("UpdatedAt")?.SetValue(entity, DateTime.UtcNow);
            }
        }
    }
}

/// <summary>
/// Conversor para guardar DateTime en UTC
/// </summary>
public class DateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public DateTimeConverter() : base(
        v => v.ToUniversalTime(),
        v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v, DateTimeKind.Utc))
    {
    }
}

/// <summary>
/// Clase base para entidades con propiedades comunes
/// </summary>
public abstract class Entity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
