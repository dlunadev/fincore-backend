using FinCore.Domain.Transactions;
using FinCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinCore.Infrastructure.Transactions;

public class TransactionRepository(AppDbContext context) : ITransactionRepository
{
  public Task<Transaction?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
    context.Transactions.FirstOrDefaultAsync(t => t.Id == id, ct);

  public async Task<(IEnumerable<Transaction> Items, int TotalCount)> GetPagedAsync(
    TransactionStatus? status,
    TransactionType? type,
    DateTime? from,
    DateTime? to,
    int page,
    int pageSize,
    CancellationToken ct = default)
  {
    var query = context.Transactions.AsQueryable();

    if (status.HasValue)
      query = query.Where(t => t.Status == status.Value);

    if (type.HasValue)
      query = query.Where(t => t.Type == type.Value);

    if (from.HasValue)
      query = query.Where(t => t.CreatedAt >= from.Value);

    if (to.HasValue)
      query = query.Where(t => t.CreatedAt <= to.Value);

    var totalCount = await query.CountAsync(ct);

    var items = await query
      .OrderByDescending(t => t.CreatedAt)
      .Skip((page - 1) * pageSize)
      .Take(pageSize)
      .ToListAsync(ct);

    return (items, totalCount);
  }

  public async Task AddAsync(Transaction transaction, CancellationToken ct = default) =>
    await context.Transactions.AddAsync(transaction, ct);

  public Task UpdateAsync(Transaction transaction, CancellationToken ct = default)
  {
    context.Transactions.Update(transaction);
    return Task.CompletedTask;
  }
}
