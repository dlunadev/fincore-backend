namespace FinCore.Application.Accounts.DTOs;

public record CreateAccountRequest(
  string AccountNumber,
  string HolderName,
  string Currency,
  decimal InitialBalance
);
