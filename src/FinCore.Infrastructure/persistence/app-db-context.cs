using FinCore.Domain.Accounts;
using FinCore.Domain.Audit;
using FinCore.Domain.Auth;
using FinCore.Domain.Transactions;
using Microsoft.EntityFrameworkCore;

namespace FinCore.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
  public DbSet<Account> Accounts => Set<Account>();
  public DbSet<Transaction> Transactions => Set<Transaction>();
  public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
  public DbSet<User> Users => Set<User>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    base.OnModelCreating(modelBuilder);
  }
}
