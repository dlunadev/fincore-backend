using FinCore.Application.Auth.DTOs;
using FinCore.Application.Auth.UseCases;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FinCore.WebAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(LoginUseCase loginUseCase) : ControllerBase
{
  [HttpPost("login")]
  [EnableRateLimiting("login")]
  public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
  {
    var response = await loginUseCase.ExecuteAsync(request, ct);
    return Ok(response);
  }
}
