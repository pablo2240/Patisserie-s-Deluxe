using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;

namespace Pastisserie.Infrastructure.Configurations;

/// <summary>
/// Configuración Fluent API para la entidad OrderStateHistory
/// </summary>
public class OrderStateHistoryConfiguration : IEntityTypeConfiguration<OrderStateHistory>
{
    public void Configure(EntityTypeBuilder<OrderStateHistory> builder)
    {
        // Tabla
        builder.ToTable("OrderStateHistories");

        // Clave primaria
        builder.HasKey(osh => osh.Id);
        builder.Property(osh => osh.Id)
            .ValueGeneratedOnAdd();

        // Propiedades requeridas
        builder.Property(osh => osh.OrderId)
            .IsRequired();

        builder.Property(osh => osh.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(osh => osh.Reason)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(osh => osh.ChangedAt)
            .IsRequired();

        // Índice
        builder.HasIndex(osh => osh.OrderId);

        // Relaciones
        builder.HasOne(osh => osh.Order)
            .WithMany(o => o.StatusHistory)
            .HasForeignKey(osh => osh.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
