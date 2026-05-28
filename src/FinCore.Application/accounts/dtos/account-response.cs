using FinCore.Domain.Accounts;

namespace FinCore.Application.Accounts.DTOs;

public record AccountResponse(
  Guid id,
  string account_number,
  string holder_name,
  string currency,
  decimal balance,
  AccountStatus status,
  DateTime created_at,
  DateTime updated_at
);
