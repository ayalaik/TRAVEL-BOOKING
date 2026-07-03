using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelBookingApp.Data;
using TravelBookingApp.Models;
using TravelBookingApp.Services;
using System;
using System.Threading.Tasks;

namespace TravelBookingApp.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PdfService _pdfService;

        public BookingController(ApplicationDbContext context, PdfService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Create(int packageId)
        {
            var package = await _context.TravelPackages
                .Include(p => p.Destination)
                .FirstOrDefaultAsync(p => p.Id == packageId);

            if (package == null || !package.IsAvailable) return NotFound();

            ViewBag.Package = package;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int packageId, int numberOfPersons, DateTime travelStartDate, string? remarks)
        {
            var package = await _context.TravelPackages.FindAsync(packageId);
            if (package == null || !package.IsAvailable) return NotFound();

            if (travelStartDate < DateTime.Now.Date.AddDays(1))
            {
                ModelState.AddModelError("", "La date de voyage doit être au moins demain.");
                ViewBag.Package = package;
                return View();
            }

            var booking = new Booking
            {
                PackageId = packageId,
                UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value!,
                NumberOfPersons = numberOfPersons,
                TravelStartDate = travelStartDate,
                TotalPrice = package.Price * numberOfPersons,
                Status = BookingStatus.EnAttente,
                CreatedAt = DateTime.Now,
                Remarks = remarks
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction("Payment", new { id = booking.Id });
        }

        public async Task<IActionResult> Payment(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Package)
                .ThenInclude(p => p.Destination)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pay(int id, string cardName, string cardNumber, string expiryDate, string cvv)
        {
            var booking = await _context.Bookings
                .Include(b => b.Package)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            booking.Status = BookingStatus.Confirmee;
            booking.Payment = new Payment
            {
                BookingId = id,
                Amount = booking.TotalPrice,
                Method = PaymentMethod.CarteBancaire,
                PaymentDate = DateTime.Now,
                TransactionId = Guid.NewGuid().ToString(),
                Status = PaymentStatus.Valide
            };

            _context.Payments.Add(booking.Payment);
            await _context.SaveChangesAsync();

            var pdf = _pdfService.GenerateReceipt(booking);
            return File(pdf, "application/pdf", $"recu_reservation_{booking.Id}.pdf");
        }
    }
}
