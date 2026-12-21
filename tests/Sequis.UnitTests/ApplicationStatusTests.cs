using FluentAssertions;
using Sequis.Domain.Entities;
using Sequis.Domain.Enums;
namespace Sequis.UnitTests;
public class ApplicationStatusTests
{
 [Theory]
 [InlineData(ApplicationStatus.Submitted,ApplicationStatus.Underwriting,true)]
 [InlineData(ApplicationStatus.Submitted,ApplicationStatus.Rejected,true)]
 [InlineData(ApplicationStatus.Underwriting,ApplicationStatus.Approved,true)]
 [InlineData(ApplicationStatus.Underwriting,ApplicationStatus.Rejected,true)]
 [InlineData(ApplicationStatus.Approved,ApplicationStatus.Underwriting,false)]
 [InlineData(ApplicationStatus.Rejected,ApplicationStatus.Approved,false)]
 [InlineData(ApplicationStatus.Submitted,ApplicationStatus.Approved,false)]
 public void Status_transition_must_follow_workflow(ApplicationStatus from,ApplicationStatus to,bool expected)
 { InsuranceApplication.CanTransition(from,to).Should().Be(expected); }
}
