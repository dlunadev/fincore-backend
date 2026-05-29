using FinCore.Domain.Transactions;

namespace FinCore.Application.Tests.Domain;

public class TransactionTests
{
  private static readonly Guid SourceId = Guid.NewGuid();
  private static readonly Guid DestId = Guid.NewGuid();

  // ── create ────────────────────────────────────────────────────────────────

  [Fact]
  public void Create_WithValidData_ReturnsPendingTransaction()
  {
    var transaction = Transaction.create(SourceId, DestId, TransactionType.Debit, 500m);

    Assert.Equal(SourceId, transaction.SourceAccountId);
    Assert.Equal(DestId, transaction.DestinationAccountId);
    Assert.Equal(500m, transaction.Amount);
    Assert.Equal(TransactionType.Debit, transaction.Type);
    Assert.Equal(TransactionStatus.Pending, transaction.Status);
    Assert.NotEqual(Guid.Empty, transaction.Id);
  }

  [Fact]
  public void Create_WithSameSourceAndDestination_ThrowsInvalidOperationException()
  {
    var sameId = Guid.NewGuid();

    Assert.Throws<InvalidOperationException>(() =>
      Transaction.create(sameId, sameId, TransactionType.Debit, 100m));
  }

  [Fact]
  public void Create_WithZeroAmount_ThrowsInvalidOperationException()
  {
    Assert.Throws<InvalidOperationException>(() =>
      Transaction.create(SourceId, DestId, TransactionType.Debit, 0m));
  }

  [Fact]
  public void Create_WithNegativeAmount_ThrowsInvalidOperationException()
  {
    Assert.Throws<InvalidOperationException>(() =>
      Transaction.create(SourceId, DestId, TransactionType.Debit, -100m));
  }

  // ── isPending ─────────────────────────────────────────────────────────────

  [Fact]
  public void IsPending_WhenPending_ReturnsTrue()
  {
    var transaction = Transaction.create(SourceId, DestId, TransactionType.Debit, 100m);
    Assert.True(transaction.isPending());
  }

  [Fact]
  public void IsPending_WhenCompleted_ReturnsFalse()
  {
    var transaction = Transaction.create(SourceId, DestId, TransactionType.Debit, 100m);
    transaction.complete();
    Assert.False(transaction.isPending());
  }

  // ── complete ──────────────────────────────────────────────────────────────

  [Fact]
  public void Complete_WhenPending_ChangesStatusToCompleted()
  {
    var transaction = Transaction.create(SourceId, DestId, TransactionType.Debit, 100m);

    transaction.complete();

    Assert.Equal(TransactionStatus.Completed, transaction.Status);
  }

  [Fact]
  public void Complete_WhenAlreadyCompleted_ThrowsInvalidOperationException()
  {
    var transaction = Transaction.create(SourceId, DestId, TransactionType.Debit, 100m);
    transaction.complete();

    Assert.Throws<InvalidOperationException>(() => transaction.complete());
  }

  [Fact]
  public void Complete_WhenRejected_ThrowsInvalidOperationException()
  {
    var transaction = Transaction.create(SourceId, DestId, TransactionType.Debit, 100m);
    transaction.reject();

    Assert.Throws<InvalidOperationException>(() => transaction.complete());
  }

  // ── reject ────────────────────────────────────────────────────────────────

  [Fact]
  public void Reject_WhenPending_ChangesStatusToRejected()
  {
    var transaction = Transaction.create(SourceId, DestId, TransactionType.Debit, 100m);

    transaction.reject();

    Assert.Equal(TransactionStatus.Rejected, transaction.Status);
  }

  [Fact]
  public void Reject_WhenAlreadyRejected_ThrowsInvalidOperationException()
  {
    var transaction = Transaction.create(SourceId, DestId, TransactionType.Debit, 100m);
    transaction.reject();

    Assert.Throws<InvalidOperationException>(() => transaction.reject());
  }

  [Fact]
  public void Reject_WhenCompleted_ThrowsInvalidOperationException()
  {
    var transaction = Transaction.create(SourceId, DestId, TransactionType.Debit, 100m);
    transaction.complete();

    Assert.Throws<InvalidOperationException>(() => transaction.reject());
  }
}
