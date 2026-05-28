using FinCore.Domain.Transactions;

namespace FinCore.Application.Audit.DTOs;

public record AuditLogResponse(
  Guid Id,
  Guid TransactionId,
  string PerformedBy,
  TransactionStatus PreviousStatus,
  TransactionStatus NewStatus,
  DateTime Timestamp
);
