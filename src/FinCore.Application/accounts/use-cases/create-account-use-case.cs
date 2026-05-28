using FinCore.Application.Accounts.DTOs;
using FinCore.Application.Common;
using FinCore.Domain.Accounts;

namespace FinCore.Application.Accounts.UseCases;

public class CreateAccountUseCase(IAccountRepository accountRepository, IUnitOfWork unitOfWork)
{
  public async Task<AccountResponse> ExecuteAsync(CreateAccountRequest request, CancellationToken ct = default)
  {
    if (await accountRepository.ExistsByAccountNumberAsync(request.AccountNumber, ct))
      throw new InvalidOperationException($"Account number '{request.AccountNumber}' is already in use.");

    var account = Account.create(request.AccountNumber, request.HolderName, request.Currency, request.InitialBalance);

    await accountRepository.AddAsync(account, ct);
    await unitOfWork.SaveChangesAsync(ct);

    return account.ToResponse();
  }
}
