using FinCore.Application.Common;
using FinCore.Domain.Accounts;
using FinCore.Domain.Audit;
using FinCore.Domain.Auth;
using FinCore.Domain.Transactions;
using FinCore.Infrastructure.Accounts;
using FinCore.Infrastructure.Audit;
using FinCore.Infrastructure.Auth;
using FinCore.Infrastructure.Persistence;
using FinCore.Infrastructure.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinCore.Infrastructure;

public static class InfrastructureServiceExtensions
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddDbContext<AppDbContext>(options =>
      options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

    services.AddScoped<IUnitOfWork, UnitOfWork>();
    services.AddScoped<IAccountRepository, AccountRepository>();
    services.AddScoped<ITransactionRepository, TransactionRepository>();
    services.AddScoped<IAuditLogRepository, AuditLogRepository>();
    services.AddScoped<IUserRepository, UserRepository>();
    services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
    services.AddScoped<IJwtTokenService, JwtTokenService>();

    return services;
  }
}
