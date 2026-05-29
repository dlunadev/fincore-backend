using FinCore.Application.Accounts.DTOs;
using FinCore.Application.Accounts.Validators;

namespace FinCore.Application.Tests.Validators;

public class CreateAccountRequestValidatorTests
{
  private readonly CreateAccountRequestValidator _sut = new();

  [Fact]
  public void Validate_WithValidRequest_Passes()
  {
    var result = _sut.Validate(new CreateAccountRequest("ACC-001", "Alice", "USD", 1000m));
    Assert.True(result.IsValid);
  }

  [Theory]
  [InlineData("", "Alice", "USD", 100)]
  [InlineData("ACC-001", "", "USD", 100)]
  [InlineData("ACC-001", "Alice", "XYZ", 100)]
  [InlineData("ACC-001", "Alice", "USD", -1)]
  public void Validate_WithInvalidData_Fails(
    string accountNumber, string holderName, string currency, decimal balance)
  {
    var result = _sut.Validate(new CreateAccountRequest(accountNumber, holderName, currency, balance));
    Assert.False(result.IsValid);
  }

  [Fact]
  public void Validate_WithZeroBalance_Passes()
  {
    var result = _sut.Validate(new CreateAccountRequest("ACC-001", "Alice", "EUR", 0m));
    Assert.True(result.IsValid);
  }
}
