using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;

namespace Pastisserie.Infrastructure.Configurations;

/// <summary>
/// Configuración Fluent API para la entidad Order
/// </summary>
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        // Tabla
        builder.ToTable("Orders");

        // Clave primaria
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id)
            .ValueGeneratedOnAdd();

        // Propiedades requeridas
        builder.Property(o => o.OrderCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(o => o.ClienteId)
            .IsRequired();

        builder.Property(o => o.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(o => o.Subtotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.ShippingCost)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.Total)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.DistanceKm)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(o => o.DeliveryAddress)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(o => o.ClientPhone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(o => o.TransactionId)
            .HasMaxLength(100);

        builder.Property(o => o.PaymentUrl)
            .HasMaxLength(500);

        builder.Property(o => o.Notes)
            .HasMaxLength(1000);

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        // Índice único en OrderCode
        builder.HasIndex(o => o.OrderCode)
            .IsUnique();

        // Índices para consultas frecuentes
        builder.HasIndex(o => o.ClienteId);
        builder.HasIndex(o => o.DomiciliarioId);
        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.CreatedAt);
        builder.HasIndex(o => o.TransactionId);

        // Relaciones
        builder.HasOne(o => o.Cliente)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Domiciliario)
            .WithMany(u => u.DeliveredOrders)
            .HasForeignKey(o => o.DomiciliarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Invoice)
            .WithOne(i => i.Order)
            .HasForeignKey<Invoice>(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.Report)
            .WithOne(r => r.Order)
            .HasForeignKey<OrderReport>(r => r.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
