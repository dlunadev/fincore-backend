using FinCore.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinCore.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
  public void Configure(EntityTypeBuilder<Account> builder)
  {
    builder.ToTable("accounts");

    builder.HasKey(a => a.Id);
    builder.Property(a => a.Id).HasColumnName("id");

    builder.Property(a => a.AccountNumber)
      .HasColumnName("account_number")
      .HasMaxLength(20)
      .IsRequired();

    builder.HasIndex(a => a.AccountNumber)
      .IsUnique()
      .HasDatabaseName("ix_accounts_account_number");

    builder.Property(a => a.HolderName)
      .HasColumnName("holder_name")
      .HasMaxLength(150)
      .IsRequired();

    builder.Property(a => a.Currency)
      .HasColumnName("currency")
      .HasMaxLength(3)
      .IsRequired();

    builder.Property(a => a.Balance)
      .HasColumnName("balance")
      .HasPrecision(18, 4)
      .IsRequired();

    builder.Property(a => a.Status)
      .HasColumnName("status")
      .HasConversion<string>()
      .IsRequired();

    builder.HasIndex(a => a.Status)
      .HasDatabaseName("ix_accounts_status");

    builder.Property(a => a.CreatedAt).HasColumnName("created_at");
    builder.Property(a => a.UpdatedAt).HasColumnName("updated_at");

    builder.Property<uint>("xmin")
      .HasColumnType("xid")
      .IsRowVersion();
  }
}
