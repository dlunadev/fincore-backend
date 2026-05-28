using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.DTOs;

public record TransactionResponse(
  Guid id,
  Guid source_account_id,
  Guid destination_account_id,
  TransactionType type,
  decimal amount,
  TransactionStatus status,
  DateTime created_at,
  DateTime updated_at
);
