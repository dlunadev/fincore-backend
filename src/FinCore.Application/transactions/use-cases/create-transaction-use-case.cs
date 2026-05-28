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
    var source = await accountRepository.GetByIdAsync(request.SourceAccountId, ct)
      ?? throw new KeyNotFoundException($"Source account '{request.SourceAccountId}' not found.");

    if (!source.isActive())
      throw new InvalidOperationException("Source account is inactive.");

    if (!source.hasSufficientBalance(request.Amount))
      throw new InvalidOperationException("Source account has insufficient balance.");

    var destination = await accountRepository.GetByIdAsync(request.DestinationAccountId, ct)
      ?? throw new KeyNotFoundException($"Destination account '{request.DestinationAccountId}' not found.");

    if (!destination.isActive())
      throw new InvalidOperationException("Destination account is inactive.");

    var transaction = Transaction.create(request.SourceAccountId, request.DestinationAccountId, request.Type, request.Amount);

    await transactionRepository.AddAsync(transaction, ct);
    await unitOfWork.SaveChangesAsync(ct);

    return transaction.ToResponse();
  }
}
