using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pastisserie.Domain.Entities;

namespace Pastisserie.Infrastructure.Configurations;

/// <summary>
/// Configuración Fluent API para la entidad Address
/// </summary>
public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        // Tabla
        builder.ToTable("Addresses");

        // Clave primaria
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
            .ValueGeneratedOnAdd();

        // Propiedades requeridas
        builder.Property(a => a.UserId)
            .IsRequired();

        builder.Property(a => a.AddressLine)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(a => a.BarrioId)
            .IsRequired();

        builder.Property(a => a.Latitude)
            .IsRequired()
            .HasPrecision(10, 7);

        builder.Property(a => a.Longitude)
            .IsRequired()
            .HasPrecision(10, 7);

        builder.Property(a => a.IsActive)
            .HasDefaultValue(true);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        // Índice único en UserId (cada usuario tiene una sola dirección)
        builder.HasIndex(a => a.UserId)
            .IsUnique();

        builder.HasIndex(a => a.BarrioId);

        // Relaciones
        builder.HasOne(a => a.User)
            .WithOne(u => u.Address)
            .HasForeignKey<Address>(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Barrio)
            .WithMany(b => b.Addresses)
            .HasForeignKey(a => a.BarrioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
