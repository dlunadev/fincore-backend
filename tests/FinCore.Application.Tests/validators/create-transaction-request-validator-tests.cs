using FinCore.Application.Transactions.DTOs;
using FinCore.Application.Transactions.Validators;
using FinCore.Domain.Transactions;

namespace FinCore.Application.Tests.Validators;

public class CreateTransactionRequestValidatorTests
{
  private readonly CreateTransactionRequestValidator _sut = new();

  [Fact]
  public void Validate_WithValidRequest_Passes()
  {
    var request = new CreateTransactionRequest(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Debit, 100m);
    var result = _sut.Validate(request);
    Assert.True(result.IsValid);
  }

  [Fact]
  public void Validate_WithSameSourceAndDestination_Fails()
  {
    var id = Guid.NewGuid();
    var request = new CreateTransactionRequest(id, id, TransactionType.Debit, 100m);
    var result = _sut.Validate(request);
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => e.PropertyName == "destination_account_id");
  }

  [Theory]
  [InlineData(0)]
  [InlineData(-50)]
  public void Validate_WithNonPositiveAmount_Fails(decimal amount)
  {
    var request = new CreateTransactionRequest(Guid.NewGuid(), Guid.NewGuid(), TransactionType.Debit, amount);
    var result = _sut.Validate(request);
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => e.PropertyName == "amount");
  }

  [Fact]
  public void Validate_WithEmptySourceId_Fails()
  {
    var request = new CreateTransactionRequest(Guid.Empty, Guid.NewGuid(), TransactionType.Debit, 100m);
    var result = _sut.Validate(request);
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => e.PropertyName == "source_account_id");
  }
}
