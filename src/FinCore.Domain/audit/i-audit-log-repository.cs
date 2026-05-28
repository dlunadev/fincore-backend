namespace FinCore.Domain.Audit;

public interface IAuditLogRepository
{
  Task<IEnumerable<AuditLog>> GetByTransactionIdAsync(Guid transactionId, CancellationToken ct = default);
  Task AddAsync(AuditLog auditLog, CancellationToken ct = default);
}
