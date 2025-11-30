using Auth33.Dto;

namespace Auth33.Services;

public interface IAuthService
{
    public Task<RegisterResponse> Register(RegisterRequest request);
    public Task<LoginResponse?> Login(LoginRequest request);
    public Task<RefreshResponse?> RefreshTokens(string refreshToken);
    public Task<bool> Logout(string refreshToken);
    public Task<GetUserResponse?> GetUser(Guid userId);
    public Task<bool> CheckEmailExists(string email);
}