using System.IO;
using System.Text;
using TravelBookingApp.Models;

namespace TravelBookingApp.Services
{
    public class PdfService
    {
        public byte[] GenerateReceipt(Booking booking)
        {
            var html = $@"
                <html>
                <head><title>Reçu</title></head>
                <body>
                    <h1>🧾 Reçu de réservation</h1>
                    <p><strong>N° :</strong> {booking.Id}</p>
                    <p><strong>Client :</strong> {booking.User?.FullName}</p>
                    <p><strong>Package :</strong> {booking.Package?.Title}</p>
                    <p><strong>Destination :</strong> {booking.Package?.Destination?.Name}</p>
                    <p><strong>Date de voyage :</strong> {booking.TravelStartDate:dd/MM/yyyy}</p>
                    <p><strong>Nombre de personnes :</strong> {booking.NumberOfPersons}</p>
                    <p><strong>Prix total :</strong> {booking.TotalPrice.ToString("C0")}</p>
                </body>
                </html>";

            return Encoding.UTF8.GetBytes(html);
        }
    }
}