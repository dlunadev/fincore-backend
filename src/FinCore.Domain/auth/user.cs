namespace FinCore.Domain.Auth;

public class User
{
  public Guid Id { get; private set; }
  public string Email { get; private set; } = default!;
  public string Name { get; private set; } = default!;
  public string PasswordHash { get; private set; } = default!;

  private User() { }

  public static User create(string email, string name, string passwordHash) => new()
  {
    Id = Guid.NewGuid(),
    Email = email.ToLowerInvariant(),
    Name = name,
    PasswordHash = passwordHash
  };
}
