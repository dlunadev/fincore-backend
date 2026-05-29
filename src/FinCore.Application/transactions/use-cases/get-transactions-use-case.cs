using FinCore.Application.Common;
using FinCore.Application.Transactions.DTOs;
using FinCore.Domain.Accounts;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.UseCases;

public class GetTransactionsUseCase(
  ITransactionRepository transactionRepository,
  IAccountRepository accountRepository)
{
  public async Task<PagedResult<TransactionResponse>> ExecuteAsync(TransactionFilterRequest filter, CancellationToken ct = default)
  {
    var (items, totalCount) = await transactionRepository.GetPagedAsync(
      filter.status, filter.type, filter.from, filter.to, filter.page, filter.page_size, ct);

    var txList = items.ToList();

    var accountIds = txList
      .SelectMany(t => new[] { t.SourceAccountId, t.DestinationAccountId })
      .Distinct();

    var accounts = (await accountRepository.GetManyByIdsAsync(accountIds, ct))
      .ToDictionary(a => a.Id);

    return new PagedResult<TransactionResponse>
    {
      Items = txList.Select(t => t.ToResponse(
        accounts.GetValueOrDefault(t.SourceAccountId),
        accounts.GetValueOrDefault(t.DestinationAccountId))),
      TotalCount = totalCount,
      Page = filter.page,
      PageSize = filter.page_size
    };
  }
}
