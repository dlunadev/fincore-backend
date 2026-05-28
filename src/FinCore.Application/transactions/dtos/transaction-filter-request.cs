using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.DTOs;

public record TransactionFilterRequest(
  TransactionStatus? Status,
  TransactionType? Type,
  DateTime? From,
  DateTime? To,
  int Page = 1,
  int PageSize = 20
);
