namespace Sequis.Domain.Entities;
public sealed class AppUser
{
 public Guid Id { get; set; } = Guid.NewGuid();
 public string Username { get; set; } = "";
 public string PasswordHash { get; set; } = "";
 public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
 public List<RefreshToken> RefreshTokens { get; set; } = [];
}
