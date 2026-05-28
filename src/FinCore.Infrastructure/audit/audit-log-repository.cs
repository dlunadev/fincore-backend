using FinCore.Domain.Audit;
using FinCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinCore.Infrastructure.Audit;

public class AuditLogRepository(AppDbContext context) : IAuditLogRepository
{
  public async Task<IEnumerable<AuditLog>> GetByTransactionIdAsync(Guid transactionId, CancellationToken ct = default) =>
    await context.AuditLogs
      .Where(l => l.TransactionId == transactionId)
      .OrderBy(l => l.Timestamp)
      .ToListAsync(ct);

  public async Task AddAsync(AuditLog auditLog, CancellationToken ct = default) =>
    await context.AuditLogs.AddAsync(auditLog, ct);
}
