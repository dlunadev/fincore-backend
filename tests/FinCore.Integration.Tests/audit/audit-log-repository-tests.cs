using FinCore.Domain.Accounts;
using FinCore.Domain.Audit;
using FinCore.Domain.Transactions;
using FinCore.Infrastructure.Accounts;
using FinCore.Infrastructure.Audit;
using FinCore.Infrastructure.Persistence;
using FinCore.Infrastructure.Transactions;

namespace FinCore.Integration.Tests.Audit;

[Collection("Database")]
public class AuditLogRepositoryTests(DatabaseFixture fixture) : IAsyncLifetime
{
  public Task InitializeAsync() => fixture.CleanAsync();
  public Task DisposeAsync() => Task.CompletedTask;

  private async Task<Transaction> SeedTransactionAsync()
  {
    var ctx = fixture.CreateDbContext();
    var uow = new UnitOfWork(ctx);
    var source = Account.create("ACC-S01", "Source", "USD", 5000m);
    var dest = Account.create("ACC-D01", "Dest", "USD", 0m);
    await new AccountRepository(ctx).AddAsync(source);
    await new AccountRepository(ctx).AddAsync(dest);
    var tx = Transaction.create(source.Id, dest.Id, TransactionType.Debit, 100m);
    await new TransactionRepository(ctx).AddAsync(tx);
    await uow.SaveChangesAsync();
    return tx;
  }

  [Fact]
  public async Task AddAsync_ThenGetByTransactionId_ReturnsLogs()
  {
    var tx = await SeedTransactionAsync();
    var ctx = fixture.CreateDbContext();
    var repo = new AuditLogRepository(ctx);
    var uow = new UnitOfWork(ctx);

    var log = AuditLog.create(tx.Id, "Admin", TransactionStatus.Pending, TransactionStatus.Completed);
    await repo.AddAsync(log);
    await uow.SaveChangesAsync();

    var readCtx = fixture.CreateDbContext();
    var results = await new AuditLogRepository(readCtx).GetByTransactionIdAsync(tx.Id);

    Assert.Single(results);
    Assert.Equal("Admin", results.First().PerformedBy);
    Assert.Equal(TransactionStatus.Pending, results.First().PreviousStatus);
    Assert.Equal(TransactionStatus.Completed, results.First().NewStatus);
  }

  [Fact]
  public async Task GetByTransactionId_ReturnsLogsOrderedByTimestamp()
  {
    var tx = await SeedTransactionAsync();
    var ctx = fixture.CreateDbContext();
    var repo = new AuditLogRepository(ctx);
    var uow = new UnitOfWork(ctx);

    await repo.AddAsync(AuditLog.create(tx.Id, "Admin", TransactionStatus.Pending, TransactionStatus.Completed));
    await uow.SaveChangesAsync();
    await Task.Delay(10);
    var ctx2 = fixture.CreateDbContext();
    await new AuditLogRepository(ctx2).AddAsync(
      AuditLog.create(tx.Id, "System", TransactionStatus.Completed, TransactionStatus.Rejected));
    await new UnitOfWork(ctx2).SaveChangesAsync();

    var readCtx = fixture.CreateDbContext();
    var results = (await new AuditLogRepository(readCtx).GetByTransactionIdAsync(tx.Id)).ToList();

    Assert.Equal(2, results.Count);
    Assert.True(results[0].Timestamp <= results[1].Timestamp);
  }
}
