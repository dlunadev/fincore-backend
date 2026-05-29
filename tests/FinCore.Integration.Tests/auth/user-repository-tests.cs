using FinCore.Domain.Auth;
using FinCore.Infrastructure.Auth;
using FinCore.Infrastructure.Persistence;

namespace FinCore.Integration.Tests.Auth;

[Collection("Database")]
public class UserRepositoryTests(DatabaseFixture fixture) : IAsyncLifetime
{
  public Task InitializeAsync() => fixture.CleanAsync();
  public Task DisposeAsync() => Task.CompletedTask;

  [Fact]
  public async Task GetByEmailAsync_WithExistingEmail_ReturnsUser()
  {
    var ctx = fixture.CreateDbContext();
    var uow = new UnitOfWork(ctx);
    var user = User.create("admin@fincore.com", "Admin", "hashed");
    await ctx.Users.AddAsync(user);
    await uow.SaveChangesAsync();

    var readCtx = fixture.CreateDbContext();
    var result = await new UserRepository(readCtx).GetByEmailAsync("admin@fincore.com");

    Assert.NotNull(result);
    Assert.Equal("Admin", result.Name);
    Assert.Equal("admin@fincore.com", result.Email);
  }

  [Fact]
  public async Task GetByEmailAsync_WithNonExistentEmail_ReturnsNull()
  {
    var ctx = fixture.CreateDbContext();
    var result = await new UserRepository(ctx).GetByEmailAsync("unknown@fincore.com");
    Assert.Null(result);
  }
}
