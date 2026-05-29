using FinCore.Application.Accounts.DTOs;
using FinCore.Application.Accounts.UseCases;
using FinCore.Application.Common;
using FinCore.Domain.Accounts;
using Moq;

namespace FinCore.Application.Tests.Accounts;

public class CreateAccountUseCaseTests
{
  private readonly Mock<IAccountRepository> _accountRepo = new();
  private readonly Mock<IUnitOfWork> _unitOfWork = new();
  private readonly CreateAccountUseCase _sut;

  public CreateAccountUseCaseTests()
  {
    _unitOfWork.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);
    _sut = new CreateAccountUseCase(_accountRepo.Object, _unitOfWork.Object);
  }

  [Fact]
  public async Task ExecuteAsync_WithValidData_ReturnsAccountResponse()
  {
    var request = new CreateAccountRequest("ACC-001", "Alice Corp", "USD", 5000m);
    _accountRepo.Setup(r => r.ExistsByAccountNumberAsync("ACC-001", default)).ReturnsAsync(false);

    var result = await _sut.ExecuteAsync(request);

    Assert.Equal("ACC-001", result.account_number);
    Assert.Equal("Alice Corp", result.holder_name);
    Assert.Equal("USD", result.currency);
    Assert.Equal(5000m, result.balance);
    Assert.Equal(AccountStatus.Active, result.status);
    _accountRepo.Verify(r => r.AddAsync(It.IsAny<Account>(), default), Times.Once);
    _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
  }

  [Fact]
  public async Task ExecuteAsync_WithExistingAccountNumber_ThrowsInvalidOperationException()
  {
    var request = new CreateAccountRequest("ACC-001", "Alice Corp", "USD", 5000m);
    _accountRepo.Setup(r => r.ExistsByAccountNumberAsync("ACC-001", default)).ReturnsAsync(true);

    await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecuteAsync(request));
    _accountRepo.Verify(r => r.AddAsync(It.IsAny<Account>(), default), Times.Never);
  }
}
