using System.ComponentModel.DataAnnotations.Schema;

namespace Auth33.Models;
[Table("refresh_tokens")]
public class RefreshToken
{
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Column("user_id")]
    public Guid UserId { get; set; }
    [Column("token")]
    public string Token { get; set; } = string.Empty;
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [Column("expires_at")]
    public DateTime ExpiresAt { get; set; }
    [Column("is_revoked")]
    public bool IsRevoked { get; set; } = false;
    
    public User User { get; set; }
}