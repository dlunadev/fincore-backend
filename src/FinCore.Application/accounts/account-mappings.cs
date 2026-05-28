using FinCore.Application.Accounts.DTOs;
using FinCore.Domain.Accounts;

namespace FinCore.Application.Accounts;

internal static class AccountMappings
{
  internal static AccountResponse ToResponse(this Account account) => new(
    account.Id,
    account.AccountNumber,
    account.HolderName,
    account.Currency,
    account.Balance,
    account.Status,
    account.CreatedAt,
    account.UpdatedAt
  );
}
