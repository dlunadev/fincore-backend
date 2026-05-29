using FinCore.Application.Transactions.DTOs;
using FluentValidation;

namespace FinCore.Application.Transactions.Validators;

public class CreateTransactionRequestValidator : AbstractValidator<CreateTransactionRequest>
{
  public CreateTransactionRequestValidator()
  {
    RuleFor(x => x.source_account_id)
      .NotEmpty().WithMessage("Source account ID is required.");

    RuleFor(x => x.destination_account_id)
      .NotEmpty().WithMessage("Destination account ID is required.")
      .NotEqual(x => x.source_account_id).WithMessage("Source and destination accounts must be different.");

    RuleFor(x => x.amount)
      .GreaterThan(0).WithMessage("Amount must be greater than zero.");
  }
}
