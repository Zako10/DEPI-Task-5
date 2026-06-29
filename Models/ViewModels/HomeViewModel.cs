namespace CinemaBookingSystem.Models.ViewModels;

public class HomeViewModel
{
    public IReadOnlyList<Movie> Movies { get; set; } = [];
    public IReadOnlyList<Showtime> UpcomingShowtimes { get; set; } = [];
}
