namespace Sequis.Domain.Entities;
public sealed class ApplicationImage
{
 public Guid Id { get; set; } = Guid.NewGuid();
 public Guid ApplicationId { get; set; }
 public InsuranceApplication? Application { get; set; }
 public string FileName { get; set; } = "";
 public string ContentType { get; set; } = "";
 public long FileSize { get; set; }
 public byte[] ImageData { get; set; } = [];
 public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
