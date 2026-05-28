using FinCore.Application.Common;
using FinCore.Application.Transactions.DTOs;
using FinCore.Domain.Audit;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Transactions.UseCases;

public class RejectTransactionUseCase(
  ITransactionRepository transactionRepository,
  IAuditLogRepository auditLogRepository,
  IUnitOfWork unitOfWork)
{
  public async Task<TransactionResponse> ExecuteAsync(Guid transactionId, string performedBy, CancellationToken ct = default)
  {
    var transaction = await transactionRepository.GetByIdAsync(transactionId, ct)
      ?? throw new KeyNotFoundException($"Transaction '{transactionId}' not found.");

    var previousStatus = transaction.Status;

    // Domain rule: only Pending can be rejected
    transaction.reject();

    var auditLog = AuditLog.create(transactionId, performedBy, previousStatus, transaction.Status);

    await transactionRepository.UpdateAsync(transaction, ct);
    await auditLogRepository.AddAsync(auditLog, ct);
    await unitOfWork.SaveChangesAsync(ct);

    return transaction.ToResponse();
  }
}
