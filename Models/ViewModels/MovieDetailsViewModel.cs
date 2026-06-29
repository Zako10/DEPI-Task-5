namespace CinemaBookingSystem.Models.ViewModels;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = new();
    public IReadOnlyList<ShowtimeAvailabilityViewModel> Showtimes { get; set; } = [];
}
