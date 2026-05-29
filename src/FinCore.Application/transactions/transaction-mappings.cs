using FinCore.Application.Transactions.DTOs;
using FinCore.Domain.Accounts;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions;

internal static class TransactionMappings
{
  internal static TransactionResponse ToResponse(
    this Transaction transaction,
    Account? sourceAccount = null,
    Account? destinationAccount = null) => new(
      transaction.Id,
      transaction.SourceAccountId,
      transaction.DestinationAccountId,
      sourceAccount is null ? null : new AccountSummaryResponse(sourceAccount.AccountNumber, sourceAccount.HolderName),
      destinationAccount is null ? null : new AccountSummaryResponse(destinationAccount.AccountNumber, destinationAccount.HolderName),
      transaction.Type,
      transaction.Amount,
      transaction.Status,
      transaction.CreatedAt,
      transaction.UpdatedAt
    );
}
