using FinCore.Application.Accounts.DTOs;
using FinCore.Application.Common;
using FinCore.Domain.Accounts;

namespace FinCore.Application.Accounts.UseCases;

public class UpdateAccountUseCase(IAccountRepository accountRepository, IUnitOfWork unitOfWork)
{
  public async Task<AccountResponse> ExecuteAsync(Guid id, UpdateAccountRequest request, CancellationToken ct = default)
  {
    var account = await accountRepository.GetByIdAsync(id, ct)
      ?? throw new KeyNotFoundException($"Account '{id}' not found.");

    account.update(request.HolderName, request.Currency);

    await accountRepository.UpdateAsync(account, ct);
    await unitOfWork.SaveChangesAsync(ct);

    return account.ToResponse();
  }
}
