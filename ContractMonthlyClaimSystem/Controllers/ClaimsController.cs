using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClaimsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Claims
        public IActionResult Index()
        {
            ViewData["ActiveTab"] = "All";
            var claims = _context.Claims.ToList();
            return View(claims);
        }

        // GET: /Claims/Create
        public IActionResult Create()
        {
            ViewData["ActiveTab"] = "Submit";
            return View(new Claim()); // Pass a new Claim object
        }

        // POST: /Claims/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Claim claim, IFormFile? document)
        {
            if (ModelState.IsValid)
            {
                claim.DateSubmitted = DateTime.Now;
                claim.CoordinatorStatus = "Pending";
                claim.ManagerStatus = "Pending";

                // Handle file upload
                if (document != null && document.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(document.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        document.CopyTo(stream);
                    }

                    claim.DocumentPath = "/uploads/" + uniqueFileName;
                }

                _context.Claims.Add(claim);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Claim submitted successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(claim);
        }

        // Dashboards
        public IActionResult ManagerDashboard()
        {
            ViewData["ActiveTab"] = "Manager";
            var claims = _context.Claims.ToList();
            return View(claims);
        }

        public IActionResult CoordinatorDashboard()
        {
            ViewData["ActiveTab"] = "Coordinator";
            var claims = _context.Claims.ToList();
            return View(claims);
        }

        // GET: /Claims/Delete/5
        public IActionResult Delete(int id)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();
            return View(claim);
        }

        // POST: /Claims/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim != null)
            {
                _context.Claims.Remove(claim);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        // Coordinator Approve/Reject
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveByCoordinator(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim != null)
            {
                claim.CoordinatorStatus = "Approved";
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(CoordinatorDashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectByCoordinator(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim != null)
            {
                claim.CoordinatorStatus = "Rejected";
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(CoordinatorDashboard));
        }

        // Manager Approve/Reject
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveByManager(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim != null)
            {
                claim.ManagerStatus = "Approved";
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(ManagerDashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectByManager(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim != null)
            {
                claim.ManagerStatus = "Rejected";
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(ManagerDashboard));
        }

        // Download uploaded document
        public IActionResult Download(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim == null || string.IsNullOrEmpty(claim.DocumentPath))
                return NotFound();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", claim.DocumentPath.TrimStart('/'));
            return PhysicalFile(filePath, "application/octet-stream", Path.GetFileName(filePath));
        }
    }
}
