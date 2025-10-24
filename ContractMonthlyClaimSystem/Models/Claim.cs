using System;
using System.ComponentModel.DataAnnotations;

namespace ContractMonthlyClaimSystem.Models
{
    public class Claim
    {
        public int Id { get; set; }

        [Required]
        public string LecturerName { get; set; } = string.Empty;

        [Required]
        public double HoursWorked { get; set; }

        [Required]
        public double HourlyRate { get; set; }

        public string Notes { get; set; } = string.Empty;
        public string DocumentPath { get; set; } = string.Empty;

        // Separate approval statuses
        public string CoordinatorStatus { get; set; } = "Pending"; // Pending, Approved, Rejected
        public string ManagerStatus { get; set; } = "Pending";     // Pending, Approved, Rejected

        public DateTime DateSubmitted { get; set; } = DateTime.Now;
    }
}
