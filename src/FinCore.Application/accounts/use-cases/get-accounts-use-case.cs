using FinCore.Application.Accounts.DTOs;
using FinCore.Application.Common;
using FinCore.Domain.Accounts;

namespace FinCore.Application.Accounts.UseCases;

public class GetAccountsUseCase(IAccountRepository accountRepository)
{
  public async Task<PagedResult<AccountResponse>> ExecuteAsync(string? search, int page, int pageSize, CancellationToken ct = default)
  {
    var (items, totalCount) = await accountRepository.GetPagedAsync(search, page, pageSize, ct);

    return new PagedResult<AccountResponse>
    {
      Items = items.Select(a => a.ToResponse()),
      TotalCount = totalCount,
      Page = page,
      PageSize = pageSize
    };
  }
}
