using FinCore.Domain.Auth;

namespace FinCore.Application.Common;

public interface IJwtTokenService
{
  (string Token, DateTime ExpiresAt) Generate(User user);
}
