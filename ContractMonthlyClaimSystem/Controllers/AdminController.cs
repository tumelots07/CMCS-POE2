using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Data;
using System.Linq;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult ReviewClaims()
        {
            var claims = _context.Claims.ToList();
            return View(claims);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string role, string status)
        {
            var claim = _context.Claims.Find(id);
            if (claim != null)
            {
                if (role == "Manager")
                {
                    claim.ManagerStatus = status;
                }
                else if (role == "Coordinator")
                {
                    claim.CoordinatorStatus = status;
                }

                _context.SaveChanges();
            }
            return RedirectToAction("ReviewClaims");
        }
    }
}
