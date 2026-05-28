using FinCore.Application.Common;
using FinCore.Domain.Accounts;

namespace FinCore.Application.Accounts.UseCases;

public class DeactivateAccountUseCase(IAccountRepository accountRepository, IUnitOfWork unitOfWork)
{
  public async Task ExecuteAsync(Guid id, CancellationToken ct = default)
  {
    var account = await accountRepository.GetByIdAsync(id, ct)
      ?? throw new KeyNotFoundException($"Account '{id}' not found.");

    account.deactivate();

    await accountRepository.UpdateAsync(account, ct);
    await unitOfWork.SaveChangesAsync(ct);
  }
}
