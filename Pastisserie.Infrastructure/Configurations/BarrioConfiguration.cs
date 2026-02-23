using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pastisserie.Domain.Entities;

namespace Pastisserie.Infrastructure.Configurations;

/// <summary>
/// Configuración Fluent API para la entidad Barrio
/// </summary>
public class BarrioConfiguration : IEntityTypeConfiguration<Barrio>
{
    public void Configure(EntityTypeBuilder<Barrio> builder)
    {
        // Tabla
        builder.ToTable("Barrios");

        // Clave primaria
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
            .ValueGeneratedOnAdd();

        // Propiedades requeridas
        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.Comuna)
            .IsRequired();

        builder.Property(b => b.Description)
            .HasMaxLength(500);

        builder.Property(b => b.IsActive)
            .HasDefaultValue(true);

        // Índice único en Name
        builder.HasIndex(b => b.Name)
            .IsUnique();

        // Índice en Comuna
        builder.HasIndex(b => b.Comuna);

        // Índice en IsActive
        builder.HasIndex(b => b.IsActive);
    }
}
