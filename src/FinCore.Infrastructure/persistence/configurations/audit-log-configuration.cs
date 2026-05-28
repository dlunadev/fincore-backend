using FinCore.Domain.Audit;
using FinCore.Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinCore.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
  public void Configure(EntityTypeBuilder<AuditLog> builder)
  {
    builder.ToTable("audit_logs");

    builder.HasKey(a => a.Id);
    builder.Property(a => a.Id).HasColumnName("id");

    builder.Property(a => a.TransactionId)
      .HasColumnName("transaction_id")
      .IsRequired();

    builder.Property(a => a.PerformedBy)
      .HasColumnName("performed_by")
      .HasMaxLength(100)
      .IsRequired();

    builder.Property(a => a.PreviousStatus)
      .HasColumnName("previous_status")
      .HasConversion<string>()
      .IsRequired();

    builder.Property(a => a.NewStatus)
      .HasColumnName("new_status")
      .HasConversion<string>()
      .IsRequired();

    builder.Property(a => a.Timestamp).HasColumnName("timestamp");

    builder.HasIndex(a => a.TransactionId)
      .HasDatabaseName("ix_audit_logs_transaction_id");

    builder.HasOne<Transaction>()
      .WithMany()
      .HasForeignKey(a => a.TransactionId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}
