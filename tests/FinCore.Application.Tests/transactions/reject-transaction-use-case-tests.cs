using FinCore.Application.Common;
using FinCore.Application.Transactions.UseCases;
using FinCore.Domain.Accounts;
using FinCore.Domain.Audit;
using FinCore.Domain.Transactions;
using Moq;

namespace FinCore.Application.Tests.Transactions;

public class RejectTransactionUseCaseTests
{
  private readonly Mock<ITransactionRepository> _transactionRepo = new();
  private readonly Mock<IAuditLogRepository> _auditRepo = new();
  private readonly Mock<IUnitOfWork> _unitOfWork = new();
  private readonly RejectTransactionUseCase _sut;

  public RejectTransactionUseCaseTests()
  {
    _unitOfWork.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);
    _sut = new RejectTransactionUseCase(_transactionRepo.Object, _auditRepo.Object, _unitOfWork.Object);
  }

  [Fact]
  public async Task ExecuteAsync_WithPendingTransaction_RejectsTransaction()
  {
    var transaction = Transaction.create(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Debit, 100m);
    _transactionRepo.Setup(r => r.GetByIdAsync(transaction.Id, default)).ReturnsAsync(transaction);

    var result = await _sut.ExecuteAsync(transaction.Id, "Admin");

    Assert.Equal(TransactionStatus.Rejected, result.status);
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
  public async Task ExecuteAsync_WithAlreadyRejectedTransaction_ThrowsInvalidOperationException()
  {
    var transaction = Transaction.create(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Debit, 100m);
    transaction.reject();

    _transactionRepo.Setup(r => r.GetByIdAsync(transaction.Id, default)).ReturnsAsync(transaction);

    await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ExecuteAsync(transaction.Id, "Admin"));
  }
}
