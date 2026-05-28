namespace FinCore.Domain.Auth;

public interface IUserRepository
{
  Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
}
