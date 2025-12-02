using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Auth33.Configuration;
using Auth33.Data;
using Auth33.Data.Repository;
using Auth33.Dto;
using Auth33.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Auth33.Services;

public class AuthService(IAuthRepository authRepository, IOptions<JwtSettings> jwtSettings) : IAuthService
{
    private readonly IAuthRepository _authRepository = authRepository;
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;

    public async Task<RegisterResponse> Register(RegisterRequest request)
    {
        var user = new User
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.Role
        };

        await _authRepository.AddUser(user);
        
        return new RegisterResponse { Id = user.Id };
    }

    public async Task<LoginResponse?> Login(LoginRequest request)
    {
        var user = await _authRepository.FindUserByEmail(request.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return null;
        }

        var accessToken = GenerateAccessToken(user);
        
        var refreshToken = GenerateRefreshToken();
        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        await _authRepository.AddRefreshToken(refreshTokenEntity);
        
        return new LoginResponse 
        { 
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
    
    public async Task<RefreshResponse?> RefreshTokens(string refreshToken)
    {
        var tokenEntity = await _authRepository.GetRefreshToken(refreshToken);

        if (tokenEntity == null)
        {
            return null;
        }
        
        _authRepository.RemoveRefreshToken(tokenEntity);
        
        var newAccessToken = GenerateAccessToken(tokenEntity.User);
        var newRefreshToken = GenerateRefreshToken();
        
        var newRefreshTokenEntity = new RefreshToken
        {
            UserId = tokenEntity.UserId,
            Token = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        await _authRepository.AddRefreshToken(newRefreshTokenEntity);

        return new RefreshResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }
    
    public async Task<bool> Logout(string refreshToken)
    {
        var tokenEntity = await _authRepository.FindRefreshToken(refreshToken);

        if (tokenEntity == null)
        {
            return false;
        }
        
        _authRepository.RemoveRefreshToken(tokenEntity);

        return true;
    }

    public async Task<GetUserResponse?> GetUser(Guid userId)
    {
        var user = await _authRepository.FindUserById(userId);

        if (user == null)
        {
            return null;
        }

        return new GetUserResponse
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ")
        };
    }
    
    private string GenerateAccessToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey);
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("session", Guid.NewGuid().ToString())
            }),
            Expires = DateTime.UtcNow.AddMinutes(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }
}