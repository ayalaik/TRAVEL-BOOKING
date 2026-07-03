using System;
using System.ComponentModel.DataAnnotations;

namespace TravelBookingApp.Models
{
    public enum BookingStatus
    {
        EnAttente,
        Confirmee,
        Annulee
    }

    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int PackageId { get; set; }

        [Required]
        public DateTime TravelStartDate { get; set; }

        [Required]
        [Range(1, 20)]
        public int NumberOfPersons { get; set; }

        public decimal TotalPrice { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.EnAttente;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? Remarks { get; set; }

        // Navigation
        public ApplicationUser? User { get; set; }
        public TravelPackage? Package { get; set; }
        public Payment? Payment { get; set; }
    }
}


