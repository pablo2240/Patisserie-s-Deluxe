using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pastisserie.Domain.Entities;

namespace Pastisserie.Infrastructure.Configurations;

/// <summary>
/// Configuración Fluent API para la entidad Promotion
/// </summary>
public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        // Tabla
        builder.ToTable("Promotions");

        // Clave primaria
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        // Propiedades requeridas
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.ProductId)
            .IsRequired();

        builder.Property(p => p.DiscountPercentage)
            .IsRequired()
            .HasPrecision(5, 2);

        builder.Property(p => p.SpecialPrice)
            .HasPrecision(18, 2);

        builder.Property(p => p.StartDate)
            .IsRequired();

        builder.Property(p => p.MaxPurchasesPerUser)
            .HasDefaultValue(0);

        builder.Property(p => p.UsedStock)
            .HasDefaultValue(0);

        builder.Property(p => p.IsActive)
            .HasDefaultValue(true);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        // Índices
        builder.HasIndex(p => p.ProductId);
        builder.HasIndex(p => p.StartDate);
        builder.HasIndex(p => p.EndDate);
        builder.HasIndex(p => p.IsActive);

        // Relaciones
        builder.HasOne(p => p.Product)
            .WithMany(prod => prod.Promotions)
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
