using CinemaBookingSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Controllers;

public class CinemasController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var cinemas = await context.Cinemas
            .Include(c => c.Halls)
                .ThenInclude(h => h.Showtimes)
                    .ThenInclude(s => s.Movie)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(cinemas);
    }
}
