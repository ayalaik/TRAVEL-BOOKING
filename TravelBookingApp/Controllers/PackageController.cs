using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelBookingApp.Data;
using TravelBookingApp.Models;

namespace TravelBookingApp.Controllers
{
    public class PackageController : Controller
    {
        private readonly ApplicationDbContext _context;
        public PackageController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Details(int id)
        {
            var package = await _context.TravelPackages
                .Include(p => p.Destination)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (package == null) return NotFound();
            return View(package);
        }
    }
}