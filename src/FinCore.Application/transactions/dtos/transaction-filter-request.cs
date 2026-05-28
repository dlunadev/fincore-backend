using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.DTOs;

public record TransactionFilterRequest(
  TransactionStatus? status,
  TransactionType? type,
  DateTime? from,
  DateTime? to,
  int page = 1,
  int page_size = 20
);
