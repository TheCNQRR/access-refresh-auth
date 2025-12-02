using Auth33.Models;
using Microsoft.EntityFrameworkCore;

namespace Auth33.Data.Repository;

public class AuthRepository(AppDbContext context) : IAuthRepository
{
    private readonly AppDbContext _context = context;
    
    public async Task AddUser(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
    
    public async Task<User?> FindUserByEmail(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> FindUserById(Guid userId)
    {
        return await _context.Users.FindAsync(userId);
    }
    
    public async Task AddRefreshToken(RefreshToken token)
    {
        await _context.RefreshTokens.AddAsync(token);
        await _context.SaveChangesAsync();
    }

    public async Task<RefreshToken?> GetRefreshToken(string refreshToken)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken && DateTime.UtcNow < rt.ExpiresAt);
    }

    public async Task RemoveRefreshToken(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Remove(refreshToken);
        await _context.SaveChangesAsync();
    }

    public async Task<RefreshToken?> FindRefreshToken(string refreshToken)
    {
        return await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);
    }
    
    public async Task<bool> CheckEmailExists(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }
}