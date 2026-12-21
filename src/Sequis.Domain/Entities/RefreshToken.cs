namespace Sequis.Domain.Entities;
public sealed class RefreshToken
{
 public Guid Id { get; set; } = Guid.NewGuid();
 public Guid UserId { get; set; }
 public AppUser? User { get; set; }
 public string TokenHash { get; set; } = "";
 public DateTime ExpiresAt { get; set; }
 public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
 public DateTime? RevokedAt { get; set; }
 public bool IsActive => RevokedAt is null && DateTime.UtcNow < ExpiresAt;
}
