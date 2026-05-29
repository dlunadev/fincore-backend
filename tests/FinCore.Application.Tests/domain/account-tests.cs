using FinCore.Domain.Accounts;

namespace FinCore.Application.Tests.Domain;

public class AccountTests
{
  // ── create ────────────────────────────────────────────────────────────────

  [Fact]
  public void Create_WithValidData_ReturnsActiveAccount()
  {
    var account = Account.create("ACC-001", "Alice Corp", "USD", 5000m);

    Assert.Equal("ACC-001", account.AccountNumber);
    Assert.Equal("Alice Corp", account.HolderName);
    Assert.Equal("USD", account.Currency);
    Assert.Equal(5000m, account.Balance);
    Assert.Equal(AccountStatus.Active, account.Status);
    Assert.NotEqual(Guid.Empty, account.Id);
  }

  // ── update ────────────────────────────────────────────────────────────────

  [Fact]
  public void Update_ChangesHolderNameAndCurrency()
  {
    var account = Account.create("ACC-001", "Old Name", "USD", 1000m);
    var before = account.UpdatedAt;

    account.update("New Name", "EUR");

    Assert.Equal("New Name", account.HolderName);
    Assert.Equal("EUR", account.Currency);
    Assert.True(account.UpdatedAt >= before);
  }

  // ── deactivate ────────────────────────────────────────────────────────────

  [Fact]
  public void Deactivate_SetsStatusToInactive()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 1000m);

    account.deactivate();

    Assert.Equal(AccountStatus.Inactive, account.Status);
    Assert.False(account.isActive());
  }

  // ── isActive ──────────────────────────────────────────────────────────────

  [Fact]
  public void IsActive_WhenActive_ReturnsTrue()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 0m);
    Assert.True(account.isActive());
  }

  [Fact]
  public void IsActive_WhenInactive_ReturnsFalse()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 0m);
    account.deactivate();
    Assert.False(account.isActive());
  }

  // ── hasSufficientBalance ──────────────────────────────────────────────────

  [Fact]
  public void HasSufficientBalance_WhenBalanceEqualToAmount_ReturnsTrue()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 500m);
    Assert.True(account.hasSufficientBalance(500m));
  }

  [Fact]
  public void HasSufficientBalance_WhenBalanceLessThanAmount_ReturnsFalse()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 100m);
    Assert.False(account.hasSufficientBalance(101m));
  }

  // ── debit ─────────────────────────────────────────────────────────────────

  [Fact]
  public void Debit_WithValidAmount_ReducesBalance()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 1000m);

    account.debit(300m);

    Assert.Equal(700m, account.Balance);
  }

  [Fact]
  public void Debit_WithExactBalance_LeavesZero()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 500m);

    account.debit(500m);

    Assert.Equal(0m, account.Balance);
  }

  [Fact]
  public void Debit_WithInsufficientBalance_ThrowsInvalidOperationException()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 100m);

    Assert.Throws<InvalidOperationException>(() => account.debit(200m));
  }

  [Fact]
  public void Debit_WithZeroAmount_ThrowsInvalidOperationException()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 1000m);

    Assert.Throws<InvalidOperationException>(() => account.debit(0m));
  }

  [Fact]
  public void Debit_WithNegativeAmount_ThrowsInvalidOperationException()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 1000m);

    Assert.Throws<InvalidOperationException>(() => account.debit(-100m));
  }

  // ── credit ────────────────────────────────────────────────────────────────

  [Fact]
  public void Credit_WithValidAmount_IncreasesBalance()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 500m);

    account.credit(200m);

    Assert.Equal(700m, account.Balance);
  }

  [Fact]
  public void Credit_WithZeroAmount_ThrowsInvalidOperationException()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 500m);

    Assert.Throws<InvalidOperationException>(() => account.credit(0m));
  }

  [Fact]
  public void Credit_WithNegativeAmount_ThrowsInvalidOperationException()
  {
    var account = Account.create("ACC-001", "Alice", "USD", 500m);

    Assert.Throws<InvalidOperationException>(() => account.credit(-50m));
  }
}
