namespace FinCore.Domain.Transactions;

public class Transaction
{
  public Guid Id { get; private set; }
  public Guid SourceAccountId { get; private set; }
  public Guid DestinationAccountId { get; private set; }
  public TransactionType Type { get; private set; }
  public decimal Amount { get; private set; }
  public TransactionStatus Status { get; private set; }
  public DateTime CreatedAt { get; private set; }
  public DateTime UpdatedAt { get; private set; }

  private Transaction() { }

  public static Transaction create(Guid sourceAccountId, Guid destinationAccountId, TransactionType type, decimal amount)
  {
    if (amount <= 0) throw new InvalidOperationException("Transaction amount must be positive.");
    if (sourceAccountId == destinationAccountId) throw new InvalidOperationException("Source and destination accounts must be different.");

    return new Transaction
    {
      Id = Guid.NewGuid(),
      SourceAccountId = sourceAccountId,
      DestinationAccountId = destinationAccountId,
      Type = type,
      Amount = amount,
      Status = TransactionStatus.Pending,
      CreatedAt = DateTime.UtcNow,
      UpdatedAt = DateTime.UtcNow
    };
  }

  public bool isPending() => Status == TransactionStatus.Pending;

  public void complete()
  {
    if (!isPending()) throw new InvalidOperationException("Only pending transactions can be completed.");
    Status = TransactionStatus.Completed;
    UpdatedAt = DateTime.UtcNow;
  }

  public void reject()
  {
    if (!isPending()) throw new InvalidOperationException("Only pending transactions can be rejected.");
    Status = TransactionStatus.Rejected;
    UpdatedAt = DateTime.UtcNow;
  }
}
