using FinCore.Application.Auth.DTOs;
using FinCore.Application.Common;
using FinCore.Domain.Auth;

namespace FinCore.Application.Auth.UseCases;

public class LoginUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
{
  public async Task<LoginResponse> ExecuteAsync(LoginRequest request, CancellationToken ct = default)
  {
    var user = await userRepository.GetByEmailAsync(request.email.ToLowerInvariant(), ct)
      ?? throw new UnauthorizedAccessException("Invalid credentials.");

    if (!passwordHasher.Verify(request.password, user.PasswordHash))
      throw new UnauthorizedAccessException("Invalid credentials.");

    var (token, expiresAt) = jwtTokenService.Generate(user);
    return new LoginResponse(token, expiresAt.ToString("o"), new UserInfo(user.Id, user.Email, user.Name));
  }
}
