using SmartInventory.Core.DTOs.Auth;

namespace SmartInventory.Core.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<string?> RefreshTokenAsync(string refreshToken);
    Task<bool> ValidateTokenAsync(string token);
}
