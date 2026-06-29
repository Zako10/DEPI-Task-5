using CinemaBookingSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Areas.Admin.Controllers;

public class BookingsController(ApplicationDbContext context) : AdminControllerBase(context)
{
    public async Task<IActionResult> Index()
    {
        var bookings = await Context.Bookings
            .Include(b => b.User)
            .Include(b => b.Showtime)!.ThenInclude(s => s.Movie)
            .Include(b => b.Showtime)!.ThenInclude(s => s.Hall)!.ThenInclude(h => h.Cinema)
            .OrderByDescending(b => b.BookedAt)
            .ToListAsync();

        return View(bookings);
    }
}
