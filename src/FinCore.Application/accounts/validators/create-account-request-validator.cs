using FinCore.Application.Accounts.DTOs;
using FluentValidation;

namespace FinCore.Application.Accounts.Validators;

public class CreateAccountRequestValidator : AbstractValidator<CreateAccountRequest>
{
  private static readonly HashSet<string> ValidCurrencies = ["USD", "EUR", "GBP", "ARS", "BRL", "MXN"];

  public CreateAccountRequestValidator()
  {
    RuleFor(x => x.account_number)
      .NotEmpty().WithMessage("Account number is required.")
      .MaximumLength(20).WithMessage("Account number must not exceed 20 characters.");

    RuleFor(x => x.holder_name)
      .NotEmpty().WithMessage("Holder name is required.")
      .MaximumLength(100).WithMessage("Holder name must not exceed 100 characters.");

    RuleFor(x => x.currency)
      .NotEmpty().WithMessage("Currency is required.")
      .Must(c => ValidCurrencies.Contains(c?.ToUpper() ?? ""))
      .WithMessage($"Currency must be one of: {string.Join(", ", ValidCurrencies)}.");

    RuleFor(x => x.initial_balance)
      .GreaterThanOrEqualTo(0).WithMessage("Initial balance must be zero or positive.");
  }
}
