namespace FinCore.Domain.Transactions;

public interface ITransactionRepository
{
  Task<Transaction?> GetByIdAsync(Guid id, CancellationToken ct = default);
  Task<(IEnumerable<Transaction> Items, int TotalCount)> GetPagedAsync(
    TransactionStatus? status,
    TransactionType? type,
    DateTime? from,
    DateTime? to,
    int page,
    int pageSize,
    CancellationToken ct = default);
  Task AddAsync(Transaction transaction, CancellationToken ct = default);
  Task UpdateAsync(Transaction transaction, CancellationToken ct = default);
}
