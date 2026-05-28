namespace FinCore.Application.Auth.DTOs;

public record LoginResponse(string token, string name, string email);
