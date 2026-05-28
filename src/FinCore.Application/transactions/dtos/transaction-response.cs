using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.DTOs;

public record TransactionResponse(
  Guid Id,
  Guid SourceAccountId,
  Guid DestinationAccountId,
  TransactionType Type,
  decimal Amount,
  TransactionStatus Status,
  DateTime CreatedAt,
  DateTime UpdatedAt
);
