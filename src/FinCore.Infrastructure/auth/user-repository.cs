using FinCore.Domain.Auth;
using FinCore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinCore.Infrastructure.Auth;

public class UserRepository(AppDbContext context) : IUserRepository
{
  public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
    context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
}
