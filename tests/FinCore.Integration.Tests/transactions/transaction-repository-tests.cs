using FinCore.Domain.Accounts;
using FinCore.Domain.Transactions;
using FinCore.Infrastructure.Accounts;
using FinCore.Infrastructure.Persistence;
using FinCore.Infrastructure.Transactions;

namespace FinCore.Integration.Tests.Transactions;

[Collection("Database")]
public class TransactionRepositoryTests(DatabaseFixture fixture) : IAsyncLifetime
{
  public Task InitializeAsync() => fixture.CleanAsync();
  public Task DisposeAsync() => Task.CompletedTask;

  private async Task<(Account source, Account dest)> SeedAccountsAsync()
  {
    var ctx = fixture.CreateDbContext();
    var repo = new AccountRepository(ctx);
    var uow = new UnitOfWork(ctx);
    var source = Account.create("ACC-S01", "Source", "USD", 10000m);
    var dest = Account.create("ACC-D01", "Dest", "USD", 0m);
    await repo.AddAsync(source);
    await repo.AddAsync(dest);
    await uow.SaveChangesAsync();
    return (source, dest);
  }

  [Fact]
  public async Task AddAsync_ThenGetById_ReturnsTransaction()
  {
    var (source, dest) = await SeedAccountsAsync();
    var ctx = fixture.CreateDbContext();
    var repo = new TransactionRepository(ctx);
    var uow = new UnitOfWork(ctx);
    var tx = Transaction.create(source.Id, dest.Id, TransactionType.Debit, 200m);

    await repo.AddAsync(tx);
    await uow.SaveChangesAsync();

    var readCtx = fixture.CreateDbContext();
    var result = await new TransactionRepository(readCtx).GetByIdAsync(tx.Id);

    Assert.NotNull(result);
    Assert.Equal(200m, result.Amount);
    Assert.Equal(TransactionStatus.Pending, result.Status);
  }

  [Fact]
  public async Task GetPagedAsync_WithStatusFilter_ReturnsOnlyMatchingTransactions()
  {
    var (source, dest) = await SeedAccountsAsync();
    var ctx = fixture.CreateDbContext();
    var repo = new TransactionRepository(ctx);
    var uow = new UnitOfWork(ctx);

    var pending = Transaction.create(source.Id, dest.Id, TransactionType.Debit, 100m);
    var completed = Transaction.create(source.Id, dest.Id, TransactionType.Debit, 200m);
    completed.complete();

    await repo.AddAsync(pending);
    await repo.AddAsync(completed);
    await uow.SaveChangesAsync();

    var readCtx = fixture.CreateDbContext();
    var (items, total) = await new TransactionRepository(readCtx)
      .GetPagedAsync(TransactionStatus.Pending, null, null, null, 1, 20);

    Assert.Equal(1, total);
    Assert.All(items, t => Assert.Equal(TransactionStatus.Pending, t.Status));
  }

  [Fact]
  public async Task GetPagedAsync_WithTypeFilter_ReturnsOnlyMatchingTransactions()
  {
    var (source, dest) = await SeedAccountsAsync();
    var ctx = fixture.CreateDbContext();
    var repo = new TransactionRepository(ctx);
    var uow = new UnitOfWork(ctx);

    await repo.AddAsync(Transaction.create(source.Id, dest.Id, TransactionType.Debit, 100m));
    await repo.AddAsync(Transaction.create(source.Id, dest.Id, TransactionType.Credit, 50m));
    await uow.SaveChangesAsync();

    var readCtx = fixture.CreateDbContext();
    var (items, total) = await new TransactionRepository(readCtx)
      .GetPagedAsync(null, TransactionType.Credit, null, null, 1, 20);

    Assert.Equal(1, total);
    Assert.All(items, t => Assert.Equal(TransactionType.Credit, t.Type));
  }

  [Fact]
  public async Task UpdateAsync_PersistsStatusChange()
  {
    var (source, dest) = await SeedAccountsAsync();
    var ctx = fixture.CreateDbContext();
    var repo = new TransactionRepository(ctx);
    var uow = new UnitOfWork(ctx);
    var tx = Transaction.create(source.Id, dest.Id, TransactionType.Debit, 300m);
    await repo.AddAsync(tx);
    await uow.SaveChangesAsync();

    var writeCtx = fixture.CreateDbContext();
    var writeRepo = new TransactionRepository(writeCtx);
    var loaded = await writeRepo.GetByIdAsync(tx.Id);
    loaded!.reject();
    await writeRepo.UpdateAsync(loaded);
    await new UnitOfWork(writeCtx).SaveChangesAsync();

    var readCtx = fixture.CreateDbContext();
    var updated = await new TransactionRepository(readCtx).GetByIdAsync(tx.Id);
    Assert.Equal(TransactionStatus.Rejected, updated!.Status);
  }
}
