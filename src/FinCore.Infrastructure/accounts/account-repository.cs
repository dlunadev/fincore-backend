using FinCore.Domain.Accounts;
using FinCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinCore.Infrastructure.Accounts;

public class AccountRepository(AppDbContext context) : IAccountRepository
{
  public Task<Account?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
    context.Accounts.FirstOrDefaultAsync(a => a.Id == id, ct);

  public Task<IEnumerable<Account>> GetManyByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default) =>
    context.Accounts.Where(a => ids.Contains(a.Id)).ToListAsync(ct).ContinueWith(t => (IEnumerable<Account>)t.Result, ct);

  public Task<Account?> GetByAccountNumberAsync(string accountNumber, CancellationToken ct = default) =>
    context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == accountNumber, ct);

  public async Task<(IEnumerable<Account> Items, int TotalCount)> GetPagedAsync(
    string? search, int page, int pageSize, CancellationToken ct = default)
  {
    var query = context.Accounts.AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
      query = query.Where(a =>
        a.HolderName.Contains(search) ||
        a.AccountNumber.Contains(search));

    var totalCount = await query.CountAsync(ct);

    var items = await query
      .OrderBy(a => a.HolderName)
      .Skip((page - 1) * pageSize)
      .Take(pageSize)
      .ToListAsync(ct);

    return (items, totalCount);
  }

  public Task<bool> ExistsByAccountNumberAsync(string accountNumber, CancellationToken ct = default) =>
    context.Accounts.AnyAsync(a => a.AccountNumber == accountNumber, ct);

  public async Task AddAsync(Account account, CancellationToken ct = default) =>
    await context.Accounts.AddAsync(account, ct);

  public Task UpdateAsync(Account account, CancellationToken ct = default)
  {
    context.Accounts.Update(account);
    return Task.CompletedTask;
  }
}
