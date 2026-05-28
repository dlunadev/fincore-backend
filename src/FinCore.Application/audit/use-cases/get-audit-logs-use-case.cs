using FinCore.Application.Audit.DTOs;
using FinCore.Domain.Audit;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Audit.UseCases;

public class GetAuditLogsUseCase(IAuditLogRepository auditLogRepository, ITransactionRepository transactionRepository)
{
  public async Task<IEnumerable<AuditLogResponse>> ExecuteAsync(Guid transactionId, CancellationToken ct = default)
  {
    var exists = await transactionRepository.GetByIdAsync(transactionId, ct);
    if (exists is null) throw new KeyNotFoundException($"Transaction '{transactionId}' not found.");

    var logs = await auditLogRepository.GetByTransactionIdAsync(transactionId, ct);

    return logs.Select(l => new AuditLogResponse(
      l.Id,
      l.TransactionId,
      l.PerformedBy,
      l.PreviousStatus,
      l.NewStatus,
      l.Timestamp
    ));
  }
}
