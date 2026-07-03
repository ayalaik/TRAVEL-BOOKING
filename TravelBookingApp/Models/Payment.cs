using System;

namespace TravelBookingApp.Models
{
    public enum PaymentMethod
    {
        CarteBancaire,
        Virement,
        Especes
    }

    public enum PaymentStatus
    {
        EnAttente,
        Valide,
        Echoue
    }

    public class Payment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string? TransactionId { get; set; }
        public PaymentStatus Status { get; set; }

        public Booking? Booking { get; set; }
    }
}