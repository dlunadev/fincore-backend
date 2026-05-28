namespace FinCore.Application.Accounts.DTOs;

public record UpdateAccountRequest(
  string holder_name,
  string currency
);
