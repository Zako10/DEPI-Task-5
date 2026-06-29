using System.Diagnostics;
using CinemaBookingSystem.Data;
using Microsoft.AspNetCore.Mvc;
using CinemaBookingSystem.Models;
using CinemaBookingSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Controllers;

public class HomeController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            Movies = await context.Movies
                .Include(m => m.Category)
                .Include(m => m.Showtimes)
                .Where(m => m.Showtimes.Any(s => s.StartsAt > DateTime.Now))
                .OrderBy(m => m.Title)
                .Take(6)
                .ToListAsync(),
            UpcomingShowtimes = await context.Showtimes
                .Include(s => s.Movie)
                .Include(s => s.Hall)!.ThenInclude(h => h.Cinema)
                .Where(s => s.StartsAt > DateTime.Now)
                .OrderBy(s => s.StartsAt)
                .Take(6)
                .ToListAsync()
        };

        return View(model);
    }

    public IActionResult Error404()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View();
    }

    public IActionResult Error500()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
