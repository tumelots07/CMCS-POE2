using Microsoft.EntityFrameworkCore;
using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models;
using Xunit;

public class ClaimDbTests
{
    [Fact]
    public void CanAddClaimToDb()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;

        using (var context = new ApplicationDbContext(options))
        {
            var claim = new Claim { LecturerName = "Bob", HoursWorked = 5, HourlyRate = 40 };
            context.Claims.Add(claim);
            context.SaveChanges();

            Assert.Equal(1, context.Claims.CountAsync().Result);
        }
    }
}
