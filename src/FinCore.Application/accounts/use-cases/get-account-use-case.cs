using FinCore.Application.Accounts.DTOs;
using FinCore.Domain.Accounts;

namespace FinCore.Application.Accounts.UseCases;

public class GetAccountUseCase(IAccountRepository accountRepository)
{
  public async Task<AccountResponse> ExecuteAsync(Guid id, CancellationToken ct = default)
  {
    var account = await accountRepository.GetByIdAsync(id, ct)
      ?? throw new KeyNotFoundException($"Account '{id}' not found.");

    return account.ToResponse();
  }
}
