using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FinCore.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
  public AppDbContext CreateDbContext(string[] args)
  {
    var connStr = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
      ?? "Host=localhost;Port=5432;Database=fincore;Username=fincore_user;Password=s3cr3t";

    var options = new DbContextOptionsBuilder<AppDbContext>()
      .UseNpgsql(connStr)
      .Options;

    return new AppDbContext(options);
  }
}
