namespace FinCore.Domain.Accounts;

public interface IAccountRepository
{
  Task<Account?> GetByIdAsync(Guid id, CancellationToken ct = default);
  Task<IEnumerable<Account>> GetManyByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
  Task<Account?> GetByAccountNumberAsync(string accountNumber, CancellationToken ct = default);
  Task<(IEnumerable<Account> Items, int TotalCount)> GetPagedAsync(string? search, int page, int pageSize, CancellationToken ct = default);
  Task<bool> ExistsByAccountNumberAsync(string accountNumber, CancellationToken ct = default);
  Task AddAsync(Account account, CancellationToken ct = default);
  Task UpdateAsync(Account account, CancellationToken ct = default);
}
