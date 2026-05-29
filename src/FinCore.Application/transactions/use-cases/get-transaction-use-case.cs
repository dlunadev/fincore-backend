using FinCore.Application.Transactions.DTOs;
using FinCore.Domain.Accounts;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.UseCases;

public class GetTransactionUseCase(
  ITransactionRepository transactionRepository,
  IAccountRepository accountRepository)
{
  public async Task<TransactionResponse> ExecuteAsync(Guid id, CancellationToken ct = default)
  {
    var transaction = await transactionRepository.GetByIdAsync(id, ct)
      ?? throw new KeyNotFoundException($"Transaction '{id}' not found.");

    var sourceAccount      = await accountRepository.GetByIdAsync(transaction.SourceAccountId, ct);
    var destinationAccount = await accountRepository.GetByIdAsync(transaction.DestinationAccountId, ct);

    return transaction.ToResponse(sourceAccount, destinationAccount);
  }
}
