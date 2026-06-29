using CinemaBookingSystem.Data;
using CinemaBookingSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Controllers;

public class MoviesController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var movies = await context.Movies
            .Include(m => m.Category)
            .Include(m => m.Showtimes)
            .Where(m => m.Showtimes.Any(s => s.StartsAt > DateTime.Now))
            .OrderBy(m => m.Title)
            .ToListAsync();

        return View(movies);
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await context.Movies
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie is null)
        {
            return NotFound();
        }

        var showtimes = await context.Showtimes
            .Include(s => s.Hall)!.ThenInclude(h => h.Cinema)
            .Include(s => s.Bookings)
            .Where(s => s.MovieId == id)
            .OrderBy(s => s.StartsAt)
            .Select(s => new ShowtimeAvailabilityViewModel
            {
                Id = s.Id,
                CinemaName = s.Hall!.Cinema!.Name,
                HallName = s.Hall.Name,
                StartsAt = s.StartsAt,
                TicketPrice = s.TicketPrice,
                AvailableSeats = s.Hall.Capacity - s.Bookings.Where(b => !b.IsCancelled).Sum(b => b.Seats)
            })
            .ToListAsync();

        return View(new MovieDetailsViewModel { Movie = movie, Showtimes = showtimes });
    }
}
