using FinCore.Application.Accounts.DTOs;
using FinCore.Application.Common;
using FinCore.Domain.Accounts;

namespace FinCore.Application.Accounts.UseCases;

public class CreateAccountUseCase(IAccountRepository accountRepository, IUnitOfWork unitOfWork)
{
  public async Task<AccountResponse> ExecuteAsync(CreateAccountRequest request, CancellationToken ct = default)
  {
    if (await accountRepository.ExistsByAccountNumberAsync(request.account_number, ct))
      throw new InvalidOperationException($"Account number '{request.account_number}' is already in use.");

    var account = Account.create(request.account_number, request.holder_name, request.currency, request.initial_balance);

    await accountRepository.AddAsync(account, ct);
    await unitOfWork.SaveChangesAsync(ct);

    return account.ToResponse();
  }
}
