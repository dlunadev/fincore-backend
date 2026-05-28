namespace FinCore.Application.Accounts.DTOs;

public record UpdateAccountRequest(
  string HolderName,
  string Currency
);
