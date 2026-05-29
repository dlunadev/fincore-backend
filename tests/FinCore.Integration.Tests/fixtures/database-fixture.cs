using DotNet.Testcontainers.Builders;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace FinCore.Integration.Tests.Fixtures;

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture> { }

public class DatabaseFixture : IAsyncLifetime
{
  private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
    .WithImage("postgres:15-alpine")
    .WithDatabase("fincore_test")
    .WithUsername("fincore_user")
    .WithPassword("test_secret")
    .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(5432))
    .Build();

  public AppDbContext CreateDbContext()
  {
    var options = new DbContextOptionsBuilder<AppDbContext>()
      .UseNpgsql(_postgres.GetConnectionString())
      .Options;
    return new AppDbContext(options);
  }

  public async Task CleanAsync()
  {
    await using var ctx = CreateDbContext();
    await ctx.Database.ExecuteSqlRawAsync(
      "TRUNCATE TABLE audit_logs, transactions, accounts, users RESTART IDENTITY CASCADE");
  }

  public async Task InitializeAsync()
  {
    await _postgres.StartAsync();
    await using var ctx = CreateDbContext();
    await ctx.Database.MigrateAsync();
  }

  public async Task DisposeAsync() => await _postgres.DisposeAsync();
}
