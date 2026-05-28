using FinCore.Application.Common;
using FinCore.Application.Transactions.DTOs;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.UseCases;

public class GetTransactionsUseCase(ITransactionRepository transactionRepository)
{
  public async Task<PagedResult<TransactionResponse>> ExecuteAsync(TransactionFilterRequest filter, CancellationToken ct = default)
  {
    var (items, totalCount) = await transactionRepository.GetPagedAsync(
      filter.Status, filter.Type, filter.From, filter.To, filter.Page, filter.PageSize, ct);

    return new PagedResult<TransactionResponse>
    {
      Items = items.Select(t => t.ToResponse()),
      TotalCount = totalCount,
      Page = filter.Page,
      PageSize = filter.PageSize
    };
  }
}
