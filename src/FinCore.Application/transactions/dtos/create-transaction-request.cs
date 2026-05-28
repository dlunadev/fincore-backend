using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.DTOs;

public record CreateTransactionRequest(
  Guid SourceAccountId,
  Guid DestinationAccountId,
  TransactionType Type,
  decimal Amount
);
