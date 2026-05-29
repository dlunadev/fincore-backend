using FinCore.Application.Accounts.UseCases;
using FinCore.Application.Common;
using FinCore.Domain.Accounts;
using Moq;

namespace FinCore.Application.Tests.Accounts;

public class DeactivateAccountUseCaseTests
{
  private readonly Mock<IAccountRepository> _accountRepo = new();
  private readonly Mock<IUnitOfWork> _unitOfWork = new();
  private readonly DeactivateAccountUseCase _sut;

  public DeactivateAccountUseCaseTests()
  {
    _unitOfWork.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);
    _sut = new DeactivateAccountUseCase(_accountRepo.Object, _unitOfWork.Object);
  }

  [Fact]
  public async Task ExecuteAsync_WithExistingAccount_DeactivatesAccount()
  {
    var account = Account.create("ACC-001", "Alice Corp", "USD", 1000m);
    _accountRepo.Setup(r => r.GetByIdAsync(account.Id, default)).ReturnsAsync(account);

    await _sut.ExecuteAsync(account.Id);

    Assert.Equal(AccountStatus.Inactive, account.Status);
    _accountRepo.Verify(r => r.UpdateAsync(account, default), Times.Once);
    _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
  }

  [Fact]
  public async Task ExecuteAsync_WithNonExistentId_ThrowsKeyNotFoundException()
  {
    var id = Guid.NewGuid();
    _accountRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Account?)null);

    await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.ExecuteAsync(id));
  }
}
