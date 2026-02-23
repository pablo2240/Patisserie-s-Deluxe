using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pastisserie.Domain.Entities;

namespace Pastisserie.Infrastructure.Configurations;

/// <summary>
/// Configuración Fluent API para la entidad Invoice
/// </summary>
public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        // Tabla
        builder.ToTable("Invoices");

        // Clave primaria
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id)
            .ValueGeneratedOnAdd();

        // Propiedades requeridas
        builder.Property(i => i.InvoiceCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(i => i.OrderId)
            .IsRequired();

        builder.Property(i => i.ClientName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(i => i.DeliveryAddress)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(i => i.ClientPhone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(i => i.Subtotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(i => i.ShippingCost)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(i => i.Total)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(i => i.TransactionId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.PdfUrl)
            .HasMaxLength(500);

        builder.Property(i => i.GeneratedAt)
            .IsRequired();

        // Índice único en InvoiceCode
        builder.HasIndex(i => i.InvoiceCode)
            .IsUnique();

        builder.HasIndex(i => i.OrderId)
            .IsUnique();

        builder.HasIndex(i => i.GeneratedAt);

        // Relaciones
        builder.HasOne(i => i.Order)
            .WithOne(o => o.Invoice)
            .HasForeignKey<Invoice>(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
