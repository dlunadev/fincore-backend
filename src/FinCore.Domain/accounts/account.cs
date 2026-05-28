namespace FinCore.Domain.Accounts;

public class Account
{
  public Guid Id { get; private set; }
  public string AccountNumber { get; private set; } = default!;
  public string HolderName { get; private set; } = default!;
  public string Currency { get; private set; } = default!;
  public decimal Balance { get; private set; }
  public AccountStatus Status { get; private set; }
  public DateTime CreatedAt { get; private set; }
  public DateTime UpdatedAt { get; private set; }

  private Account() { }

  public static Account create(string accountNumber, string holderName, string currency, decimal initialBalance)
  {
    return new Account
    {
      Id = Guid.NewGuid(),
      AccountNumber = accountNumber,
      HolderName = holderName,
      Currency = currency,
      Balance = initialBalance,
      Status = AccountStatus.Active,
      CreatedAt = DateTime.UtcNow,
      UpdatedAt = DateTime.UtcNow
    };
  }

  public void update(string holderName, string currency)
  {
    HolderName = holderName;
    Currency = currency;
    UpdatedAt = DateTime.UtcNow;
  }

  public void deactivate()
  {
    Status = AccountStatus.Inactive;
    UpdatedAt = DateTime.UtcNow;
  }

  public bool isActive() => Status == AccountStatus.Active;

  public bool hasSufficientBalance(decimal amount) => Balance >= amount;

  public void debit(decimal amount)
  {
    if (amount <= 0) throw new InvalidOperationException("Debit amount must be positive.");
    if (!hasSufficientBalance(amount)) throw new InvalidOperationException("Insufficient balance.");
    Balance -= amount;
    UpdatedAt = DateTime.UtcNow;
  }

  public void credit(decimal amount)
  {
    if (amount <= 0) throw new InvalidOperationException("Credit amount must be positive.");
    Balance += amount;
    UpdatedAt = DateTime.UtcNow;
  }
}
