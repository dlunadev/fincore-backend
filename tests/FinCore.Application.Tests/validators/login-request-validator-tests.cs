using FinCore.Application.Auth.DTOs;
using FinCore.Application.Auth.Validators;

namespace FinCore.Application.Tests.Validators;

public class LoginRequestValidatorTests
{
  private readonly LoginRequestValidator _sut = new();

  [Fact]
  public void Validate_WithValidRequest_Passes()
  {
    var result = _sut.Validate(new LoginRequest("user@example.com", "secret123"));
    Assert.True(result.IsValid);
  }

  [Theory]
  [InlineData("", "secret123")]
  [InlineData("not-an-email", "secret123")]
  public void Validate_WithInvalidEmail_Fails(string email, string password)
  {
    var result = _sut.Validate(new LoginRequest(email, password));
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => e.PropertyName == "email");
  }

  [Theory]
  [InlineData("user@example.com", "")]
  [InlineData("user@example.com", "abc")]
  public void Validate_WithInvalidPassword_Fails(string email, string password)
  {
    var result = _sut.Validate(new LoginRequest(email, password));
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => e.PropertyName == "password");
  }
}
