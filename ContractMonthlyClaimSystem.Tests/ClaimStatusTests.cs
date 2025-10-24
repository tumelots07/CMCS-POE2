using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ClaimStatusTests
{
    [Fact]
    public void NewClaim_HasPendingStatus()
    {
        // Arrange: in-memory database
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "NewClaimDb")
            .Options;

        using (var context = new ApplicationDbContext(options))
        {
            var claim = new Claim
            {
                LecturerName = "Charlie",
                HoursWorked = 6,
                HourlyRate = 40
            };

            // Act
            context.Claims.Add(claim);
            context.SaveChanges();

            // Assert: both statuses should start as Pending
            var savedClaim = context.Claims.Find(claim.Id);
            Assert.Equal("Pending", savedClaim.ManagerStatus);
            Assert.Equal("Pending", savedClaim.CoordinatorStatus);
        }
    }

    [Fact]
    public void StatusUpdates_WhenApprovedOrRejected()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "UpdateStatusDb")
            .Options;

        using (var context = new ApplicationDbContext(options))
        {
            var claim = new Claim
            {
                LecturerName = "Dana",
                HoursWorked = 9,
                HourlyRate = 55
            };
            context.Claims.Add(claim);
            context.SaveChanges();

            // Approve the claim by Manager
            claim.ManagerStatus = "Approved";
            context.SaveChanges();
            var approvedClaim = context.Claims.Find(claim.Id);
            Assert.Equal("Approved", approvedClaim.ManagerStatus);

            // Reject the claim by Coordinator
            approvedClaim.CoordinatorStatus = "Rejected";
            context.SaveChanges();
            var rejectedClaim = context.Claims.Find(claim.Id);
            Assert.Equal("Rejected", rejectedClaim.CoordinatorStatus);
        }
    }
}
