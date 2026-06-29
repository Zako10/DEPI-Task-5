using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CinemaBookingSystem.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    public int ShowtimeId { get; set; }

    public Showtime? Showtime { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public IdentityUser? User { get; set; }

    [Range(1, 20)]
    public int Seats { get; set; }

    [DataType(DataType.Currency)]
    public decimal TotalPrice { get; set; }

    public DateTime BookedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CancelledAt { get; set; }

    public bool IsCancelled { get; set; }
}
