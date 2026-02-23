using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pastisserie.Domain.Entities;

namespace Pastisserie.Infrastructure.Configurations;

/// <summary>
/// Configuración Fluent API para la entidad CartReservation
/// </summary>
public class CartReservationConfiguration : IEntityTypeConfiguration<CartReservation>
{
    public void Configure(EntityTypeBuilder<CartReservation> builder)
    {
        // Tabla
        builder.ToTable("CartReservations");

        // Clave primaria
        builder.HasKey(cr => cr.Id);
        builder.Property(cr => cr.Id)
            .ValueGeneratedOnAdd();

        // Propiedades requeridas
        builder.Property(cr => cr.UserId)
            .IsRequired();

        builder.Property(cr => cr.ProductId)
            .IsRequired();

        builder.Property(cr => cr.Quantity)
            .IsRequired();

        builder.Property(cr => cr.ReservedAt)
            .IsRequired();

        builder.Property(cr => cr.ExpiresAt)
            .IsRequired();

        builder.Property(cr => cr.IsActive)
            .HasDefaultValue(true);

        // Índices
        builder.HasIndex(cr => cr.UserId);
        builder.HasIndex(cr => cr.ProductId);
        builder.HasIndex(cr => cr.ExpiresAt);
        builder.HasIndex(cr => cr.IsActive);

        // Índice compuesto único para evitar reservas duplicadas del mismo producto
        builder.HasIndex(cr => new { cr.UserId, cr.ProductId, cr.IsActive })
            .IsUnique()
            .HasFilter("[IsActive] = 1");

        // Relaciones
        builder.HasOne(cr => cr.User)
            .WithMany()
            .HasForeignKey(cr => cr.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cr => cr.Product)
            .WithMany(p => p.CartReservations)
            .HasForeignKey(cr => cr.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
