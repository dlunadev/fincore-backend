using System.Security.Claims;
using FinCore.Application.Audit.UseCases;
using FinCore.Application.Transactions.DTOs;
using FinCore.Application.Transactions.UseCases;
using FinCore.Domain.Transactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinCore.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/transactions")]
public class TransactionsController(
  GetTransactionsUseCase getTransactions,
  GetTransactionUseCase getTransaction,
  CreateTransactionUseCase createTransaction,
  CompleteTransactionUseCase completeTransaction,
  RejectTransactionUseCase rejectTransaction,
  GetAuditLogsUseCase getAuditLogs) : ControllerBase
{
  [HttpGet]
  public async Task<IActionResult> GetAll(
    [FromQuery] TransactionStatus? status,
    [FromQuery] TransactionType? type,
    [FromQuery] DateTime? from,
    [FromQuery] DateTime? to,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 20,
    CancellationToken ct = default)
  {
    var filter = new TransactionFilterRequest(status, type, from, to, page, pageSize);
    var result = await getTransactions.ExecuteAsync(filter, ct);
    return Ok(result);
  }

  [HttpGet("{id:guid}")]
  public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
  {
    var result = await getTransaction.ExecuteAsync(id, ct);
    return Ok(result);
  }

  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateTransactionRequest request, CancellationToken ct)
  {
    var result = await createTransaction.ExecuteAsync(request, ct);
    return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
  }

  [HttpPatch("{id:guid}/complete")]
  public async Task<IActionResult> Complete(Guid id, CancellationToken ct)
  {
    var result = await completeTransaction.ExecuteAsync(id, CurrentUser(), ct);
    return Ok(result);
  }

  [HttpPatch("{id:guid}/reject")]
  public async Task<IActionResult> Reject(Guid id, CancellationToken ct)
  {
    var result = await rejectTransaction.ExecuteAsync(id, CurrentUser(), ct);
    return Ok(result);
  }

  [HttpGet("{id:guid}/audit")]
  public async Task<IActionResult> GetAudit(Guid id, CancellationToken ct)
  {
    var result = await getAuditLogs.ExecuteAsync(id, ct);
    return Ok(result);
  }

  private string CurrentUser() =>
    User.FindFirstValue(ClaimTypes.Name) ?? "unknown";
}
