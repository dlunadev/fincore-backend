using FinCore.Application.Common;
using FinCore.Application.Transactions.DTOs;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.UseCases;

public class GetTransactionsUseCase(ITransactionRepository transactionRepository)
{
  public async Task<PagedResult<TransactionResponse>> ExecuteAsync(TransactionFilterRequest filter, CancellationToken ct = default)
  {
    var (items, totalCount) = await transactionRepository.GetPagedAsync(
      filter.status, filter.type, filter.from, filter.to, filter.page, filter.page_size, ct);

    return new PagedResult<TransactionResponse>
    {
      Items = items.Select(t => t.ToResponse()),
      TotalCount = totalCount,
      Page = filter.page,
      PageSize = filter.page_size
    };
  }
}
