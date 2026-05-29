using FinCore.Application.Accounts.UseCases;
using FinCore.Domain.Accounts;
using Moq;

namespace FinCore.Application.Tests.Accounts;

public class GetAccountsUseCaseTests
{
  private readonly Mock<IAccountRepository> _accountRepo = new();
  private readonly GetAccountsUseCase _sut;

  public GetAccountsUseCaseTests() =>
    _sut = new GetAccountsUseCase(_accountRepo.Object);

  [Fact]
  public async Task ExecuteAsync_ReturnsPagedResult()
  {
    var accounts = new List<Account>
    {
      Account.create("ACC-001", "Alice Corp", "USD", 1000m),
      Account.create("ACC-002", "Bob Ltd", "USD", 2000m),
    };
    _accountRepo.Setup(r => r.GetPagedAsync(null, 1, 20, default))
      .ReturnsAsync((accounts, 2));

    var result = await _sut.ExecuteAsync(null, 1, 20);

    Assert.Equal(2, result.TotalCount);
    Assert.Equal(1, result.Page);
    Assert.Equal(20, result.PageSize);
    Assert.Equal(1, result.TotalPages);
    Assert.Equal(2, result.Items.Count());
  }
}
