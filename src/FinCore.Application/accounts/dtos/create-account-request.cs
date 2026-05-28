namespace FinCore.Application.Accounts.DTOs;

public record CreateAccountRequest(
  string account_number,
  string holder_name,
  string currency,
  decimal initial_balance
);
