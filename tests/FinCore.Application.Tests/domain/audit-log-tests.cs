using FinCore.Domain.Audit;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Tests.Domain;

public class AuditLogTests
{
  [Fact]
  public void Create_WithValidData_ReturnsAuditLogWithCorrectValues()
  {
    var transactionId = Guid.NewGuid();

    var log = AuditLog.create(transactionId, "Admin", TransactionStatus.Pending, TransactionStatus.Completed);

    Assert.NotEqual(Guid.Empty, log.Id);
    Assert.Equal(transactionId, log.TransactionId);
    Assert.Equal("Admin", log.PerformedBy);
    Assert.Equal(TransactionStatus.Pending, log.PreviousStatus);
    Assert.Equal(TransactionStatus.Completed, log.NewStatus);
    Assert.True(log.Timestamp <= DateTime.UtcNow);
  }
}
