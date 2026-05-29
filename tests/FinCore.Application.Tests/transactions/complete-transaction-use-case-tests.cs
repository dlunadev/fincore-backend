using FinCore.Application.Common;
using FinCore.Application.Transactions.UseCases;
using FinCore.Domain.Accounts;
using FinCore.Domain.Audit;
using FinCore.Domain.Transactions;
using Moq;

namespace FinCore.Application.Tests.Transactions;

public class CompleteTransactionUseCaseTests
{
  private readonly Mock<ITransactionRepository> _transactionRepo = new();
  private readonly Mock<IAccountRepository> _accountRepo = new();
  private readonly Mock<IAuditLogRepository> _auditRepo = new();
  private readonly Mock<IUnitOfWork> _unitOfWork = new();
  private readonly CompleteTransactionUseCase _sut;

  public CompleteTransactionUseCaseTests()
  {
    _unitOfWork.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);
    _sut = new CompleteTransactionUseCase(
      _transactionRepo.Object, _accountRepo.Object, _auditRepo.Object, _unitOfWork.Object);
  }

  [Fact]
  public async Task ExecuteAsync_WithPendingTransaction_CompletesAndAdjustsBalances()
  {
    var source = Account.create("ACC-001", "Alice", "USD", 1000m);
    var dest = Account.create("ACC-002", "Bob", "USD", 500m);
    var transaction = Transaction.create(source.Id, dest.Id, TransactionType.Debit, 300m);

    _transactionRepo.Setup(r => r.GetByIdAsync(transaction.Id, default)).ReturnsAsync(transaction);
    _accountRepo.Setup(r => r.GetByIdAsync(source.Id, default)).ReturnsAsync(source);
    _accountRepo.Setup(r => r.GetByIdAsync(dest.Id, default)).ReturnsAsync(dest);

    var result = await _sut.ExecuteAsync(transaction.Id, "Admin");

    Assert.Equal(TransactionStatus.Completed, result.status);
    Assert.Equal(700m, source.Balance);
    Assert.Equal(800m, dest.Balance);
    _auditRepo.Verify(r => r.AddAsync(It.IsAny<AuditLog>(), default), Times.Once);
    _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
  }

  [Fact]
  public async Task ExecuteAsync_WithNonExistentTransaction_ThrowsKeyNotFoundException()
  {
    var id = Guid.NewGuid();
    _transactionRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Transaction?)null);

    await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.ExecuteAsync(id, "Admin"));
  }

  [Fact]
  public async Task ExecuteAsync_WithAlreadyCompletedTransaction_ThrowsInvalidOperationException()
  {
    var source = Account.create("ACC-001", "Alice", "USD", 1000m);
    var dest = Account.create("ACC-002", "Bob", "USD", 500m);
    var transaction = Transaction.create(source.Id, dest.Id, TransactionType.Debit, 200m);
    transaction.complete();

    _transactionRepo.Setup(r => r.GetByIdAsync(transaction.Id, default)).ReturnsAsync(transaction);
    _accountRepo.Setup(r => r.GetByIdAsync(source.Id, default)).ReturnsAsync(source);
    _accountRepo.Setup(r => r.GetByIdAsync(dest.Id, default)).ReturnsAsync(dest);

    await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecuteAsync(transaction.Id, "Admin"));
  }
}
