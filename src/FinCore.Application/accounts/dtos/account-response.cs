using FinCore.Domain.Accounts;

namespace FinCore.Application.Accounts.DTOs;

public record AccountResponse(
  Guid Id,
  string AccountNumber,
  string HolderName,
  string Currency,
  decimal Balance,
  AccountStatus Status,
  DateTime CreatedAt,
  DateTime UpdatedAt
);
