using FinCore.Application.Transactions.DTOs;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions;

internal static class TransactionMappings
{
  internal static TransactionResponse ToResponse(this Transaction transaction) => new(
    transaction.Id,
    transaction.SourceAccountId,
    transaction.DestinationAccountId,
    transaction.Type,
    transaction.Amount,
    transaction.Status,
    transaction.CreatedAt,
    transaction.UpdatedAt
  );
}
