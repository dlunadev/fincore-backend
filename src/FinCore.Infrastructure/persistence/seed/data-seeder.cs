using FinCore.Domain.Accounts;
using FinCore.Domain.Audit;
using FinCore.Domain.Auth;
using FinCore.Domain.Transactions;
using Microsoft.EntityFrameworkCore;

namespace FinCore.Infrastructure.Persistence.Seed;

public static class DataSeeder
{
  public static async Task SeedAsync(AppDbContext context)
  {
    if (await context.Accounts.AnyAsync()) return;

    if (!await context.Users.AnyAsync())
    {
      var admin = User.create("admin@fincore.com", "Admin", BCrypt.Net.BCrypt.HashPassword("Admin123!"));
      await context.Users.AddAsync(admin);
      await context.SaveChangesAsync();
    }

    var accounts = new[]
    {
      Account.create("ACC-001", "Empresa Logística SA",   "USD", 150_000.00m),
      Account.create("ACC-002", "Comercial Andina Ltda",  "USD",  85_000.00m),
      Account.create("ACC-003", "Inversiones Norte SpA",  "USD", 220_000.00m),
      Account.create("ACC-004", "Distribuidora Sur Eirl", "USD",  40_000.00m),
      Account.create("ACC-005", "Constructora Delta SA",  "USD",   5_000.00m),
    };

    // ACC-005 inactiva para validar la regla de negocio
    accounts[4].deactivate();

    await context.Accounts.AddRangeAsync(accounts);
    await context.SaveChangesAsync();

    var transactions = new List<Transaction>
    {
      Transaction.create(accounts[0].Id, accounts[1].Id, TransactionType.Debit,  12_000.00m),
      Transaction.create(accounts[1].Id, accounts[2].Id, TransactionType.Credit,  8_500.00m),
      Transaction.create(accounts[2].Id, accounts[0].Id, TransactionType.Debit,  30_000.00m),
      Transaction.create(accounts[0].Id, accounts[3].Id, TransactionType.Credit,  5_200.00m),
      Transaction.create(accounts[3].Id, accounts[1].Id, TransactionType.Debit,   3_000.00m),
      Transaction.create(accounts[1].Id, accounts[3].Id, TransactionType.Credit, 15_000.00m),
      Transaction.create(accounts[2].Id, accounts[3].Id, TransactionType.Debit,   7_500.00m),
      Transaction.create(accounts[0].Id, accounts[2].Id, TransactionType.Credit, 20_000.00m),
      Transaction.create(accounts[3].Id, accounts[2].Id, TransactionType.Debit,   1_800.00m),
      Transaction.create(accounts[1].Id, accounts[0].Id, TransactionType.Credit,  9_000.00m),
    };

    await context.Transactions.AddRangeAsync(transactions);
    await context.SaveChangesAsync();

    // Complete transactions[0] and transactions[2] — adjust balances and generate audit logs
    CompleteWithAudit(context, transactions[0], accounts[0], accounts[1]);
    CompleteWithAudit(context, transactions[2], accounts[2], accounts[0]);

    // Reject transactions[4]
    RejectWithAudit(context, transactions[4]);

    // Leave the rest as Pending
    await context.SaveChangesAsync();
  }

  private static void CompleteWithAudit(AppDbContext context, Transaction tx, Account source, Account destination)
  {
    tx.complete();
    source.debit(tx.Amount);
    destination.credit(tx.Amount);
    context.AuditLogs.Add(AuditLog.create(tx.Id, "system-seed", TransactionStatus.Pending, TransactionStatus.Completed));
  }

  private static void RejectWithAudit(AppDbContext context, Transaction tx)
  {
    tx.reject();
    context.AuditLogs.Add(AuditLog.create(tx.Id, "system-seed", TransactionStatus.Pending, TransactionStatus.Rejected));
  }
}
