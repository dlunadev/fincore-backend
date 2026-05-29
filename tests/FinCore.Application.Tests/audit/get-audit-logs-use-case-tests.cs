using FinCore.Application.Audit.UseCases;
using FinCore.Domain.Audit;
using FinCore.Domain.Transactions;
using Moq;

namespace FinCore.Application.Tests.Audit;

public class GetAuditLogsUseCaseTests
{
  private readonly Mock<IAuditLogRepository> _auditRepo = new();
  private readonly Mock<ITransactionRepository> _transactionRepo = new();
  private readonly GetAuditLogsUseCase _sut;

  public GetAuditLogsUseCaseTests() =>
    _sut = new GetAuditLogsUseCase(_auditRepo.Object, _transactionRepo.Object);

  [Fact]
  public async Task ExecuteAsync_WithExistingTransaction_ReturnsAuditLogs()
  {
    var transaction = Transaction.create(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Debit, 100m);
    var logs = new List<AuditLog>
    {
      AuditLog.create(transaction.Id, "Admin", TransactionStatus.Pending, TransactionStatus.Completed),
    };

    _transactionRepo.Setup(r => r.GetByIdAsync(transaction.Id, default)).ReturnsAsync(transaction);
    _auditRepo.Setup(r => r.GetByTransactionIdAsync(transaction.Id, default)).ReturnsAsync(logs);

    var result = await _sut.ExecuteAsync(transaction.Id);

    Assert.Single(result);
    Assert.Equal(transaction.Id, result.First().transaction_id);
    Assert.Equal("Admin", result.First().performed_by);
    Assert.Equal(TransactionStatus.Pending, result.First().previous_status);
    Assert.Equal(TransactionStatus.Completed, result.First().new_status);
  }

  [Fact]
  public async Task ExecuteAsync_WithNonExistentTransaction_ThrowsKeyNotFoundException()
  {
    var id = Guid.NewGuid();
    _transactionRepo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Transaction?)null);

    await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.ExecuteAsync(id));
  }
}
