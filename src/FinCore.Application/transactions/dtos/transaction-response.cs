using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.DTOs;

public record AccountSummaryResponse(string account_number, string holder_name);

public record TransactionResponse(
  Guid id,
  Guid source_account_id,
  Guid destination_account_id,
  AccountSummaryResponse? source_account,
  AccountSummaryResponse? destination_account,
  TransactionType type,
  decimal amount,
  TransactionStatus status,
  DateTime created_at,
  DateTime updated_at
);
