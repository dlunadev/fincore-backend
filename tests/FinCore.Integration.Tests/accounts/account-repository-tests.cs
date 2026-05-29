using FinCore.Domain.Accounts;
using FinCore.Infrastructure.Accounts;
using FinCore.Infrastructure.Persistence;

namespace FinCore.Integration.Tests.Accounts;

[Collection("Database")]
public class AccountRepositoryTests(DatabaseFixture fixture) : IAsyncLifetime
{
  public Task InitializeAsync() => fixture.CleanAsync();
  public Task DisposeAsync() => Task.CompletedTask;

  private (AccountRepository repo, UnitOfWork uow, AppDbContext ctx) Create()
  {
    var ctx = fixture.CreateDbContext();
    return (new AccountRepository(ctx), new UnitOfWork(ctx), ctx);
  }

  [Fact]
  public async Task AddAsync_ThenGetById_ReturnsAccount()
  {
    var (repo, uow, _) = Create();
    var account = Account.create("ACC-001", "Alice Corp", "USD", 5000m);

    await repo.AddAsync(account);
    await uow.SaveChangesAsync();

    var (readRepo, _, _) = Create();
    var result = await readRepo.GetByIdAsync(account.Id);

    Assert.NotNull(result);
    Assert.Equal("ACC-001", result.AccountNumber);
    Assert.Equal(5000m, result.Balance);
  }

  [Fact]
  public async Task GetByAccountNumberAsync_ReturnsCorrectAccount()
  {
    var (repo, uow, _) = Create();
    var account = Account.create("ACC-002", "Bob Ltd", "EUR", 1000m);
    await repo.AddAsync(account);
    await uow.SaveChangesAsync();

    var (readRepo, _, _) = Create();
    var result = await readRepo.GetByAccountNumberAsync("ACC-002");

    Assert.NotNull(result);
    Assert.Equal("Bob Ltd", result.HolderName);
  }

  [Fact]
  public async Task ExistsByAccountNumberAsync_WhenExists_ReturnsTrue()
  {
    var (repo, uow, _) = Create();
    await repo.AddAsync(Account.create("ACC-003", "Carol SA", "USD", 0m));
    await uow.SaveChangesAsync();

    var (readRepo, _, _) = Create();
    Assert.True(await readRepo.ExistsByAccountNumberAsync("ACC-003"));
    Assert.False(await readRepo.ExistsByAccountNumberAsync("ACC-999"));
  }

  [Fact]
  public async Task GetPagedAsync_WithSearch_ReturnsMatchingAccounts()
  {
    var (repo, uow, _) = Create();
    await repo.AddAsync(Account.create("ACC-010", "Acme Corp", "USD", 0m));
    await repo.AddAsync(Account.create("ACC-011", "Beta Inc", "USD", 0m));
    await repo.AddAsync(Account.create("ACC-012", "Acme Partners", "USD", 0m));
    await uow.SaveChangesAsync();

    var (readRepo, _, _) = Create();
    var (items, total) = await readRepo.GetPagedAsync("Acme", 1, 20);

    Assert.Equal(2, total);
    Assert.All(items, a => Assert.Contains("Acme", a.HolderName));
  }

  [Fact]
  public async Task GetPagedAsync_WithPagination_RespectsPageSize()
  {
    var (repo, uow, _) = Create();
    for (var i = 1; i <= 5; i++)
      await repo.AddAsync(Account.create($"ACC-10{i}", $"Company {i}", "USD", 0m));
    await uow.SaveChangesAsync();

    var (readRepo, _, _) = Create();
    var (items, total) = await readRepo.GetPagedAsync(null, 1, 2);

    Assert.Equal(5, total);
    Assert.Equal(2, items.Count());
  }

  [Fact]
  public async Task UpdateAsync_PersistsChanges()
  {
    var (repo, uow, _) = Create();
    var account = Account.create("ACC-020", "Old Name", "USD", 500m);
    await repo.AddAsync(account);
    await uow.SaveChangesAsync();

    var (writeRepo, writeUow, _) = Create();
    var loaded = await writeRepo.GetByIdAsync(account.Id);
    loaded!.update("New Name", "EUR");
    await writeRepo.UpdateAsync(loaded);
    await writeUow.SaveChangesAsync();

    var (readRepo, _, _) = Create();
    var updated = await readRepo.GetByIdAsync(account.Id);
    Assert.Equal("New Name", updated!.HolderName);
    Assert.Equal("EUR", updated.Currency);
  }
}
