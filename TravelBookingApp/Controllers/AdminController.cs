using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelBookingApp.Data;
using TravelBookingApp.Models;

namespace TravelBookingApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/CreateDestination
        public IActionResult CreateDestination() => View();

        // POST: /Admin/CreateDestination
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDestination(Destination model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.Now;
                _context.Destinations.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Destinations));
            }
            return View(model);
        }

        // GET: /Admin/DeleteDestination/5
        public async Task<IActionResult> DeleteDestination(int id)
        {
            var destination = await _context.Destinations.FindAsync(id);
            if (destination == null) return NotFound();
            return View(destination);
        }

        [HttpPost, ActionName("DeleteDestination")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDestinationConfirmed(int id)
        {
            var destination = await _context.Destinations.FindAsync(id);
            if (destination != null)
            {
                _context.Destinations.Remove(destination);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Destinations));
        }

        // GET: /Admin/Packages
        public async Task<IActionResult> Packages()
        {
            var packages = await _context.TravelPackages
                .Include(p => p.Destination)
                .ToListAsync();
            return View(packages);
        }

        // GET: /Admin/CreatePackage
        public IActionResult CreatePackage()
        {
            ViewBag.Destinations = new SelectList(_context.Destinations, "Id", "Name");
            return View();
        }

        // POST: /Admin/CreatePackage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePackage(TravelPackage model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.Now;
                _context.TravelPackages.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Packages));
            }

            ViewBag.Destinations = new SelectList(_context.Destinations, "Id", "Name", model.DestinationId);
            return View(model);
        }

        // GET: /Admin/EditPackage/5
        public async Task<IActionResult> EditPackage(int id)
        {
            var package = await _context.TravelPackages.FindAsync(id);
            if (package == null) return NotFound();

            ViewBag.Destinations = new SelectList(_context.Destinations, "Id", "Name", package.DestinationId);
            return View(package);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPackage(int id, TravelPackage model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.TravelPackages.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Packages));
            }

            ViewBag.Destinations = new SelectList(_context.Destinations, "Id", "Name", model.DestinationId);
            return View(model);
        }

        // GET: /Admin/DeletePackage/5
        public async Task<IActionResult> DeletePackage(int id)
        {
            var package = await _context.TravelPackages
                .Include(p => p.Destination)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (package == null) return NotFound();
            return View(package);
        }

        [HttpPost, ActionName("DeletePackage")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePackageConfirmed(int id)
        {
            var package = await _context.TravelPackages.FindAsync(id);
            if (package != null)
            {
                _context.TravelPackages.Remove(package);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Packages));
        }

        // GET: /Admin/EditDestination/5
        public async Task<IActionResult> EditDestination(int id)
        {
            var destination = await _context.Destinations.FindAsync(id);
            if (destination == null) return NotFound();
            return View(destination);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDestination(int id, Destination model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Destinations.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Destinations));
            }
            return View(model);
        }

        // GET: /Admin/Destinations
        public async Task<IActionResult> Destinations()
        {
            var destinations = await _context.Destinations.ToListAsync();
            return View(destinations);
        }
    }
}