using FinCore.Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinCore.Infrastructure.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
  public void Configure(EntityTypeBuilder<Transaction> builder)
  {
    builder.ToTable("transactions");

    builder.HasKey(t => t.Id);
    builder.Property(t => t.Id).HasColumnName("id");

    builder.Property(t => t.SourceAccountId)
      .HasColumnName("source_account_id")
      .IsRequired();

    builder.Property(t => t.DestinationAccountId)
      .HasColumnName("destination_account_id")
      .IsRequired();

    builder.Property(t => t.Type)
      .HasColumnName("type")
      .HasConversion<string>()
      .IsRequired();

    builder.Property(t => t.Amount)
      .HasColumnName("amount")
      .HasPrecision(18, 4)
      .IsRequired();

    builder.Property(t => t.Status)
      .HasColumnName("status")
      .HasConversion<string>()
      .IsRequired();

    builder.Property(t => t.CreatedAt).HasColumnName("created_at");
    builder.Property(t => t.UpdatedAt).HasColumnName("updated_at");

    // Indexes for filterable fields (spec requirement)
    builder.HasIndex(t => t.Status).HasDatabaseName("ix_transactions_status");
    builder.HasIndex(t => t.Type).HasDatabaseName("ix_transactions_type");
    builder.HasIndex(t => t.CreatedAt).HasDatabaseName("ix_transactions_created_at");
    builder.HasIndex(t => t.SourceAccountId).HasDatabaseName("ix_transactions_source_account_id");
    builder.HasIndex(t => t.DestinationAccountId).HasDatabaseName("ix_transactions_destination_account_id");

    // FK relationships (no cascade delete — preserve history)
    builder.HasOne<Domain.Accounts.Account>()
      .WithMany()
      .HasForeignKey(t => t.SourceAccountId)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne<Domain.Accounts.Account>()
      .WithMany()
      .HasForeignKey(t => t.DestinationAccountId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}
