using System;
using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ClaimApprovalTests
{
    [Fact]
    public void ApproveClaim_ByManager_ChangesManagerStatusToApproved()
    {
        // Arrange: create in-memory database
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "ApproveClaimDb")
            .Options;

        using (var context = new ApplicationDbContext(options))
        {
            // Add a claim
            var claim = new Claim
            {
                LecturerName = "Alice",
                HoursWorked = 10,
                HourlyRate = 50
            };
            context.Claims.Add(claim);
            context.SaveChanges();

            // Act: approve the claim by Manager
            claim.ManagerStatus = "Approved";
            context.SaveChanges();

            // Assert: check that ManagerStatus is updated
            var savedClaim = context.Claims.Find(claim.Id);
            Assert.Equal("Approved", savedClaim.ManagerStatus);
        }
    }

    [Fact]
    public void RejectClaim_ByCoordinator_ChangesCoordinatorStatusToRejected()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "RejectClaimDb")
            .Options;

        using (var context = new ApplicationDbContext(options))
        {
            var claim = new Claim
            {
                LecturerName = "Bob",
                HoursWorked = 8,
                HourlyRate = 45
            };
            context.Claims.Add(claim);
            context.SaveChanges();

            // Act: reject the claim by Coordinator
            claim.CoordinatorStatus = "Rejected";
            context.SaveChanges();

            // Assert: check that CoordinatorStatus is updated
            var savedClaim = context.Claims.Find(claim.Id);
            Assert.Equal("Rejected", savedClaim.CoordinatorStatus);
        }
    }
}
