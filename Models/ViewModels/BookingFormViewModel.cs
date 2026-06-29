using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.Models.ViewModels;

public class BookingFormViewModel
{
    public int ShowtimeId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
    public string CinemaName { get; set; } = string.Empty;
    public string HallName { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }
    public decimal TicketPrice { get; set; }
    public int AvailableSeats { get; set; }

    [Range(1, 20)]
    public int Seats { get; set; } = 1;

    public decimal TotalPrice => TicketPrice * Seats;
}
