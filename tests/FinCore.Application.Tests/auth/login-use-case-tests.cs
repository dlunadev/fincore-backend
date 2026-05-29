using FinCore.Application.Auth.DTOs;
using FinCore.Application.Auth.UseCases;
using FinCore.Application.Common;
using FinCore.Domain.Auth;
using Moq;

namespace FinCore.Application.Tests.Auth;

public class LoginUseCaseTests
{
  private readonly Mock<IUserRepository> _userRepo = new();
  private readonly Mock<IPasswordHasher> _hasher = new();
  private readonly Mock<IJwtTokenService> _jwtService = new();
  private readonly LoginUseCase _sut;

  public LoginUseCaseTests() =>
    _sut = new LoginUseCase(_userRepo.Object, _hasher.Object, _jwtService.Object);

  [Fact]
  public async Task ExecuteAsync_WithValidCredentials_ReturnsLoginResponse()
  {
    var user = User.create("admin@fincore.com", "Admin", "hashed");
    var expiresAt = DateTime.UtcNow.AddHours(1);
    var request = new LoginRequest("admin@fincore.com", "Admin123!");

    _userRepo.Setup(r => r.GetByEmailAsync("admin@fincore.com", default)).ReturnsAsync(user);
    _hasher.Setup(h => h.Verify("Admin123!", "hashed")).Returns(true);
    _jwtService.Setup(j => j.Generate(user)).Returns(("fake-token", expiresAt));

    var result = await _sut.ExecuteAsync(request);

    Assert.Equal("fake-token", result.token);
    Assert.Equal("admin@fincore.com", result.user.email);
    Assert.Equal("Admin", result.user.name);
  }

  [Fact]
  public async Task ExecuteAsync_WithNonExistentEmail_ThrowsUnauthorizedAccessException()
  {
    _userRepo.Setup(r => r.GetByEmailAsync("unknown@fincore.com", default))
      .ReturnsAsync((User?)null);

    await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
      _sut.ExecuteAsync(new LoginRequest("unknown@fincore.com", "pass")));
  }

  [Fact]
  public async Task ExecuteAsync_WithWrongPassword_ThrowsUnauthorizedAccessException()
  {
    var user = User.create("admin@fincore.com", "Admin", "hashed");
    _userRepo.Setup(r => r.GetByEmailAsync("admin@fincore.com", default)).ReturnsAsync(user);
    _hasher.Setup(h => h.Verify("wrongpass", "hashed")).Returns(false);

    await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
      _sut.ExecuteAsync(new LoginRequest("admin@fincore.com", "wrongpass")));
  }
}
