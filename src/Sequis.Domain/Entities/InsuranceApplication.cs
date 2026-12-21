using Sequis.Domain.Enums;
namespace Sequis.Domain.Entities;
public sealed class InsuranceApplication
{
 public Guid Id { get; set; } = Guid.NewGuid();
 public string ApplicationNumber { get; set; } = "";
 public string CustomerName { get; set; } = "";
 public string ProductCode { get; set; } = "";
 public decimal Premium { get; set; }
 public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;
 public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
 public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
 public List<ApplicationImage> Images { get; set; } = [];
 public static bool CanTransition(ApplicationStatus from, ApplicationStatus to) => from switch
 { ApplicationStatus.Submitted => to is ApplicationStatus.Underwriting or ApplicationStatus.Rejected,
   ApplicationStatus.Underwriting => to is ApplicationStatus.Approved or ApplicationStatus.Rejected,
   _ => false };
}
