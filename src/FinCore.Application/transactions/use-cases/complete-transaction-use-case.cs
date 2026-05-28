using FinCore.Application.Common;
using FinCore.Application.Transactions.DTOs;
using FinCore.Domain.Accounts;
using FinCore.Domain.Audit;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.UseCases;

public class CompleteTransactionUseCase(
  ITransactionRepository transactionRepository,
  IAccountRepository accountRepository,
  IAuditLogRepository auditLogRepository,
  IUnitOfWork unitOfWork)
{
  public async Task<TransactionResponse> ExecuteAsync(Guid transactionId, string performedBy, CancellationToken ct = default)
  {
    var transaction = await transactionRepository.GetByIdAsync(transactionId, ct)
      ?? throw new KeyNotFoundException($"Transaction '{transactionId}' not found.");

    var previousStatus = transaction.Status;

    var source = await accountRepository.GetByIdAsync(transaction.SourceAccountId, ct)
      ?? throw new KeyNotFoundException("Source account not found.");

    var destination = await accountRepository.GetByIdAsync(transaction.DestinationAccountId, ct)
      ?? throw new KeyNotFoundException("Destination account not found.");

    // Domain rules enforced inside Complete(), Debit() and Credit()
    transaction.complete();
    source.debit(transaction.Amount);
    destination.credit(transaction.Amount);

    var auditLog = AuditLog.create(transactionId, performedBy, previousStatus, transaction.Status);

    await transactionRepository.UpdateAsync(transaction, ct);
    await accountRepository.UpdateAsync(source, ct);
    await accountRepository.UpdateAsync(destination, ct);
    await auditLogRepository.AddAsync(auditLog, ct);
    await unitOfWork.SaveChangesAsync(ct);

    return transaction.ToResponse();
  }
}
