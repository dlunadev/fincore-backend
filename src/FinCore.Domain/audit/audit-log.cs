using FinCore.Domain.Transactions;

namespace FinCore.Domain.Audit;

public class AuditLog
{
  public Guid Id { get; private set; }
  public Guid TransactionId { get; private set; }
  public string PerformedBy { get; private set; } = default!;
  public TransactionStatus PreviousStatus { get; private set; }
  public TransactionStatus NewStatus { get; private set; }
  public DateTime Timestamp { get; private set; }

  private AuditLog() { }

  public static AuditLog create(Guid transactionId, string performedBy, TransactionStatus previousStatus, TransactionStatus newStatus)
  {
    return new AuditLog
    {
      Id = Guid.NewGuid(),
      TransactionId = transactionId,
      PerformedBy = performedBy,
      PreviousStatus = previousStatus,
      NewStatus = newStatus,
      Timestamp = DateTime.UtcNow
    };
  }
}
