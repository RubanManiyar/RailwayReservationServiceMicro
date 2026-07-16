using AuthService.DTOs;
namespace AuthService.Interfaces;
public interface IAuthService
{
    Task<string> RegisterAsync(RegisterRequest request);
    Task<LoginResponse?> LoginAsync(LoginRequest request);
}