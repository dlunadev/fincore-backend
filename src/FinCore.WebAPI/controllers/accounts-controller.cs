using FinCore.Application.Accounts.DTOs;
using FinCore.Application.Accounts.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinCore.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/accounts")]
public class AccountsController(
  GetAccountsUseCase getAccounts,
  GetAccountUseCase getAccount,
  CreateAccountUseCase createAccount,
  UpdateAccountUseCase updateAccount,
  DeactivateAccountUseCase deactivateAccount) : ControllerBase
{
  [HttpGet]
  public async Task<IActionResult> GetAll(
    [FromQuery] string? search,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 20,
    CancellationToken ct = default)
  {
    var result = await getAccounts.ExecuteAsync(search, page, pageSize, ct);
    return Ok(result);
  }

  [HttpGet("{id:guid}")]
  public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
  {
    var result = await getAccount.ExecuteAsync(id, ct);
    return Ok(result);
  }

  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateAccountRequest request, CancellationToken ct)
  {
    var result = await createAccount.ExecuteAsync(request, ct);
    return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
  }

  [HttpPut("{id:guid}")]
  public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAccountRequest request, CancellationToken ct)
  {
    var result = await updateAccount.ExecuteAsync(id, request, ct);
    return Ok(result);
  }

  [HttpPatch("{id:guid}/deactivate")]
  public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
  {
    await deactivateAccount.ExecuteAsync(id, ct);
    return NoContent();
  }
}
