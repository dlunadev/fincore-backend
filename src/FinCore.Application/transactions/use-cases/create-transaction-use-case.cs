using FinCore.Application.Common;
using FinCore.Application.Transactions.DTOs;
using FinCore.Domain.Accounts;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.UseCases;

public class CreateTransactionUseCase(
  ITransactionRepository transactionRepository,
  IAccountRepository accountRepository,
  IUnitOfWork unitOfWork)
{
  public async Task<TransactionResponse> ExecuteAsync(CreateTransactionRequest request, CancellationToken ct = default)
  {
    var source = await accountRepository.GetByIdAsync(request.source_account_id, ct)
      ?? throw new KeyNotFoundException($"Source account '{request.source_account_id}' not found.");

    if (!source.isActive())
      throw new InvalidOperationException("Source account is inactive.");

    if (!source.hasSufficientBalance(request.amount))
      throw new InvalidOperationException("Source account has insufficient balance.");

    var destination = await accountRepository.GetByIdAsync(request.destination_account_id, ct)
      ?? throw new KeyNotFoundException($"Destination account '{request.destination_account_id}' not found.");

    if (!destination.isActive())
      throw new InvalidOperationException("Destination account is inactive.");

    if (source.Currency != destination.Currency)
      throw new InvalidOperationException(
        $"Currency mismatch: source account is {source.Currency}, destination is {destination.Currency}.");

    var transaction = Transaction.create(request.source_account_id, request.destination_account_id, request.type, request.amount);

    await transactionRepository.AddAsync(transaction, ct);
    await unitOfWork.SaveChangesAsync(ct);

    return transaction.ToResponse();
  }
}
