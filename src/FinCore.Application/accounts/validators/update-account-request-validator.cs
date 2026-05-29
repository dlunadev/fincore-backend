using FinCore.Application.Accounts.DTOs;
using FluentValidation;

namespace FinCore.Application.Accounts.Validators;

public class UpdateAccountRequestValidator : AbstractValidator<UpdateAccountRequest>
{
  private static readonly HashSet<string> ValidCurrencies = ["USD", "EUR", "GBP", "ARS", "BRL", "MXN"];

  public UpdateAccountRequestValidator()
  {
    RuleFor(x => x.holder_name)
      .NotEmpty().WithMessage("Holder name is required.")
      .MaximumLength(100).WithMessage("Holder name must not exceed 100 characters.");

    RuleFor(x => x.currency)
      .NotEmpty().WithMessage("Currency is required.")
      .Must(c => ValidCurrencies.Contains(c?.ToUpper() ?? ""))
      .WithMessage($"Currency must be one of: {string.Join(", ", ValidCurrencies)}.");
  }
}
