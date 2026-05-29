using FinCore.Application.Accounts.DTOs;
using FinCore.Application.Accounts.UseCases;
using FinCore.Application.Common;
using FinCore.Domain.Accounts;
using Moq;

namespace FinCore.Application.Tests.Accounts;

public class UpdateAccountUseCaseTests
{
  private readonly Mock<IAccountRepository> _accountRepo = new();
  private readonly Mock<IUnitOfWork> _unitOfWork = new();
  private readonly UpdateAccountUseCase _sut;

  public UpdateAccountUseCaseTests()
  {
    _unitOfWork.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);
    _sut = new UpdateAccountUseCase(_accountRepo.Object, _unitOfWork.Object);
  }

  [Fact]
  public async Task ExecuteAsync_WithExistingAccount_ReturnsUpdatedResponse()
  {
    var account = Account.create("ACC-001", "Old Name", "USD", 1000m);
    var request = new UpdateAccountRequest("New Name", "EUR");
    _accountRepo.Setup(r => r.GetByIdAsync(account.Id, default)).ReturnsAsync(account);

    var result = await _sut.ExecuteAsync(account.Id, request);

    Assert.Equal("New Name", result.holder_name);
    Assert.Equal("EUR", result.currency);
    _accountRepo.Verify(r => r.UpdateAsync(account, default), Times.Once);
  }

  [Fact]
  public async Task ExecuteAsync_WithNonExistentId_ThrowsKeyNotFoundException()
  {
    var id = Guid.NewGuid();
    _accountRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Account?)null);

    await Assert.ThrowsAsync<KeyNotFoundException>(() =>
      _sut.ExecuteAsync(id, new UpdateAccountRequest("Name", "USD")));
  }
}
