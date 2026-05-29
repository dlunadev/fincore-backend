using FinCore.Application.Transactions.DTOs;
using FluentValidation;

namespace FinCore.Application.Transactions.Validators;

public class TransactionFilterRequestValidator : AbstractValidator<TransactionFilterRequest>
{
  public TransactionFilterRequestValidator()
  {
    RuleFor(x => x.page)
      .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

    RuleFor(x => x.page_size)
      .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

    When(x => x.from.HasValue && x.to.HasValue, () =>
      RuleFor(x => x.from)
        .LessThanOrEqualTo(x => x.to).WithMessage("'from' must be before or equal to 'to'."));
  }
}
