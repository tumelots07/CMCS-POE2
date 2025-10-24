using Xunit;
using ContractMonthlyClaimSystem.Models;

public class ClaimTests
{
    [Fact]
    public void NewClaim_HasDefaultStatusPending()
    {
        // Arrange
        var claim = new Claim
        {
            LecturerName = "Alice",
            HoursWorked = 8,
            HourlyRate = 50
        };

        // Assert: both statuses should default to Pending
        Assert.Equal("Pending", claim.ManagerStatus);
        Assert.Equal("Pending", claim.CoordinatorStatus);
    }
}
