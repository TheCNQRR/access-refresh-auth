using Auth33.Models;

namespace Auth33.Data.Repository;

public interface IAuthRepository
{
    public Task AddUser(User user);
    public Task<User?> FindUserByEmail(string email);
    public Task<User?> FindUserById(Guid userId);
    public Task AddRefreshToken(RefreshToken token);
    public Task<RefreshToken?> GetRefreshToken(string refreshToken);
    public void RemoveRefreshToken(RefreshToken refreshToken);
    public Task<RefreshToken?> FindRefreshToken(string refreshToken);
    public Task<bool> CheckEmailExists(string email);
}