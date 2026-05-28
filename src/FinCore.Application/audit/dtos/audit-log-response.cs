using FinCore.Domain.Transactions;

namespace FinCore.Application.Audit.DTOs;

public record AuditLogResponse(
  Guid id,
  Guid transaction_id,
  string performed_by,
  TransactionStatus previous_status,
  TransactionStatus new_status,
  DateTime timestamp
);
