using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;

namespace Pastisserie.Infrastructure.Configurations;

/// <summary>
/// Configuración Fluent API para la entidad Payment
/// CUMPLIMIENTO PCI-DSS: Solo almacena EstadoPago e IdTransaccion
/// </summary>
public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        // Tabla
        builder.ToTable("Payments");

        // Clave primaria
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        // Propiedades requeridas
        builder.Property(p => p.OrderId)
            .IsRequired();

        builder.Property(p => p.TransactionId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.Currency)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("COP");

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(p => p.StatusMessage)
            .HasMaxLength(500);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        // Índice único en TransactionId (no puede haber dos pagos con el mismo ID de transacción)
        builder.HasIndex(p => p.TransactionId)
            .IsUnique();

        // Índice en OrderId para búsquedas rápidas
        builder.HasIndex(p => p.OrderId);

        // Índice en Status para consultas por estado
        builder.HasIndex(p => p.Status);

        // Índice compuesto para búsquedas frecuentes
        builder.HasIndex(p => new { p.OrderId, p.Status });

        // Relación con Order (uno a muchos)
        builder.HasOne(p => p.Order)
            .WithMany()
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Payments_Orders");
    }
}
