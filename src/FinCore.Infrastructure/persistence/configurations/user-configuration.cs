using FinCore.Domain.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinCore.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
  public void Configure(EntityTypeBuilder<User> builder)
  {
    builder.ToTable("users");

    builder.HasKey(u => u.Id);
    builder.Property(u => u.Id).HasColumnName("id");

    builder.Property(u => u.Email)
      .HasColumnName("email")
      .HasMaxLength(200)
      .IsRequired();

    builder.HasIndex(u => u.Email)
      .IsUnique()
      .HasDatabaseName("ix_users_email");

    builder.Property(u => u.Name)
      .HasColumnName("name")
      .HasMaxLength(100)
      .IsRequired();

    builder.Property(u => u.PasswordHash)
      .HasColumnName("password_hash")
      .IsRequired();
  }
}
