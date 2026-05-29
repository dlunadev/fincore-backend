using FinCore.Application.Transactions.UseCases;
using FinCore.Domain.Accounts;
using FinCore.Domain.Transactions;
using Moq;

namespace FinCore.Application.Tests.Transactions;

public class GetTransactionUseCaseTests
{
  private readonly Mock<ITransactionRepository> _transactionRepo = new();
  private readonly Mock<IAccountRepository> _accountRepo = new();
  private readonly GetTransactionUseCase _sut;

  public GetTransactionUseCaseTests() =>
    _sut = new GetTransactionUseCase(_transactionRepo.Object, _accountRepo.Object);

  [Fact]
  public async Task ExecuteAsync_WithExistingId_ReturnsTransactionResponse()
  {
    var transaction = Transaction.create(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Credit, 500m);
    _transactionRepo.Setup(r => r.GetByIdAsync(transaction.Id, default)).ReturnsAsync(transaction);

    var result = await _sut.ExecuteAsync(transaction.Id);

    Assert.Equal(transaction.Id, result.id);
    Assert.Equal(500m, result.amount);
    Assert.Equal(TransactionStatus.Pending, result.status);
  }

  [Fact]
  public async Task ExecuteAsync_WithNonExistentId_ThrowsKeyNotFoundException()
  {
    var id = Guid.NewGuid();
    _transactionRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Transaction?)null);

    await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.ExecuteAsync(id));
  }
}
