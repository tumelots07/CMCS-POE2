using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class LecturerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public LecturerController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult SubmitClaim() => View();

        [HttpPost]
        public IActionResult SubmitClaim(Claim claim, IFormFile Document)
        {
            if (Document != null)
            {
                var uploadPath = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, Document.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    Document.CopyTo(stream);
                }
                claim.DocumentPath = "/uploads/" + Document.FileName;
            }

            _context.Claims.Add(claim);
            _context.SaveChanges();

            ViewBag.Message = "Claim submitted successfully!";
            return View();
        }

        public IActionResult TrackClaims(string lecturerName)
        {
            var claims = _context.Claims
                .Where(c => c.LecturerName == lecturerName)
                .ToList();
            return View(claims);
        }
    }
}
