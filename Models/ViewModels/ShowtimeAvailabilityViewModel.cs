namespace CinemaBookingSystem.Models.ViewModels;

public class ShowtimeAvailabilityViewModel
{
    public int Id { get; set; }
    public string CinemaName { get; set; } = string.Empty;
    public string HallName { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }
    public decimal TicketPrice { get; set; }
    public int AvailableSeats { get; set; }
    public bool HasStarted => StartsAt <= DateTime.Now;
}
