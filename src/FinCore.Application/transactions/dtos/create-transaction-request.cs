using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.DTOs;

public record CreateTransactionRequest(
  Guid source_account_id,
  Guid destination_account_id,
  TransactionType type,
  decimal amount
);
