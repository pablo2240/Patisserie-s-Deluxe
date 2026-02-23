using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;

namespace Pastisserie.Infrastructure.Configurations;

/// <summary>
/// Configuración Fluent API para la entidad OrderReport
/// </summary>
public class OrderReportConfiguration : IEntityTypeConfiguration<OrderReport>
{
    public void Configure(EntityTypeBuilder<OrderReport> builder)
    {
        // Tabla
        builder.ToTable("OrderReports");

        // Clave primaria
        builder.HasKey(or => or.Id);
        builder.Property(or => or.Id)
            .ValueGeneratedOnAdd();

        // Propiedades requeridas
        builder.Property(or => or.OrderId)
            .IsRequired();

        builder.Property(or => or.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(or => or.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(or => or.ResolutionType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(or => or.ResolutionNotes)
            .HasMaxLength(1000);

        builder.Property(or => or.CreatedAt)
            .IsRequired();

        builder.Property(or => or.ExpiresAt)
            .IsRequired();

        // Índice único en OrderId (un pedido solo puede tener un reporte)
        builder.HasIndex(or => or.OrderId)
            .IsUnique();

        builder.HasIndex(or => or.Status);

        // Relaciones
        builder.HasOne(or => or.Order)
            .WithOne(o => o.Report)
            .HasForeignKey<OrderReport>(or => or.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
