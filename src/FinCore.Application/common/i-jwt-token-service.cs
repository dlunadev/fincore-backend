using FinCore.Domain.Auth;

namespace FinCore.Application.Common;

public interface IJwtTokenService
{
  string Generate(User user);
}
