using FinCore.Application.Accounts.UseCases;
using FinCore.Domain.Accounts;
using Moq;

namespace FinCore.Application.Tests.Accounts;

public class GetAccountUseCaseTests
{
  private readonly Mock<IAccountRepository> _accountRepo = new();
  private readonly GetAccountUseCase _sut;

  public GetAccountUseCaseTests() =>
    _sut = new GetAccountUseCase(_accountRepo.Object);

  [Fact]
  public async Task ExecuteAsync_WithExistingId_ReturnsAccountResponse()
  {
    var account = Account.create("ACC-001", "Alice Corp", "USD", 1000m);
    _accountRepo.Setup(r => r.GetByIdAsync(account.Id, default)).ReturnsAsync(account);

    var result = await _sut.ExecuteAsync(account.Id);

    Assert.Equal(account.Id, result.id);
    Assert.Equal("ACC-001", result.account_number);
  }

  [Fact]
  public async Task ExecuteAsync_WithNonExistentId_ThrowsKeyNotFoundException()
  {
    var id = Guid.NewGuid();
    _accountRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Account?)null);

    await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.ExecuteAsync(id));
  }
}
