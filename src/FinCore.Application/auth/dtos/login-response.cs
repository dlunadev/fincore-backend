namespace FinCore.Application.Auth.DTOs;

public record UserInfo(Guid id, string email, string name);

public record LoginResponse(string token, string expires_at, UserInfo user);
