using FinCore.Application.Transactions.DTOs;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.UseCases;

public class GetTransactionUseCase(ITransactionRepository transactionRepository)
{
  public async Task<TransactionResponse> ExecuteAsync(Guid id, CancellationToken ct = default)
  {
    var transaction = await transactionRepository.GetByIdAsync(id, ct)
      ?? throw new KeyNotFoundException($"Transaction '{id}' not found.");

    return transaction.ToResponse();
  }
}
