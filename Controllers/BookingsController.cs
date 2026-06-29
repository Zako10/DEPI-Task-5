using CinemaBookingSystem.Data;
using CinemaBookingSystem.Models;
using CinemaBookingSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Controllers;

[Authorize]
public class BookingsController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);
        var bookings = await context.Bookings
            .Include(b => b.Showtime)!.ThenInclude(s => s.Movie)
            .Include(b => b.Showtime)!.ThenInclude(s => s.Hall)!.ThenInclude(h => h.Cinema)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.Showtime!.StartsAt)
            .ToListAsync();

        return View(bookings);
    }

    public async Task<IActionResult> Create(int showtimeId)
    {
        var model = await BuildBookingModelAsync(showtimeId);
        if (model is null)
        {
            return NotFound();
        }

        if (model.StartsAt <= DateTime.Now)
        {
            TempData["Error"] = "This showtime has already started.";
            return RedirectToAction("Details", "Movies", new { id = await GetMovieIdAsync(showtimeId) });
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingFormViewModel model)
    {
        var current = await BuildBookingModelAsync(model.ShowtimeId);
        if (current is null)
        {
            return NotFound();
        }

        current.Seats = model.Seats;
        if (!ModelState.IsValid)
        {
            return View(current);
        }

        if (current.StartsAt <= DateTime.Now)
        {
            ModelState.AddModelError(string.Empty, "You cannot book a showtime that has already started.");
            return View(current);
        }

        if (model.Seats > current.AvailableSeats)
        {
            ModelState.AddModelError(nameof(model.Seats), $"Only {current.AvailableSeats} seats are left.");
            return View(current);
        }

        var booking = new Booking
        {
            ShowtimeId = model.ShowtimeId,
            UserId = userManager.GetUserId(User)!,
            Seats = model.Seats,
            TotalPrice = current.TicketPrice * model.Seats,
            BookedAt = DateTime.UtcNow
        };

        context.Bookings.Add(booking);
        await context.SaveChangesAsync();
        TempData["Success"] = "Your booking was created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = userManager.GetUserId(User);
        var booking = await context.Bookings
            .Include(b => b.Showtime)
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

        if (booking is null)
        {
            return NotFound();
        }

        if (booking.IsCancelled)
        {
            TempData["Error"] = "This booking is already cancelled.";
        }
        else if (booking.Showtime!.StartsAt <= DateTime.Now)
        {
            TempData["Error"] = "You cannot cancel a booking after the showtime has started.";
        }
        else
        {
            booking.IsCancelled = true;
            booking.CancelledAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            TempData["Success"] = "Booking cancelled successfully.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<BookingFormViewModel?> BuildBookingModelAsync(int showtimeId)
    {
        return await context.Showtimes
            .Include(s => s.Movie)
            .Include(s => s.Hall)!.ThenInclude(h => h.Cinema)
            .Include(s => s.Bookings)
            .Where(s => s.Id == showtimeId)
            .Select(s => new BookingFormViewModel
            {
                ShowtimeId = s.Id,
                MovieTitle = s.Movie!.Title,
                CinemaName = s.Hall!.Cinema!.Name,
                HallName = s.Hall.Name,
                StartsAt = s.StartsAt,
                TicketPrice = s.TicketPrice,
                AvailableSeats = s.Hall.Capacity - s.Bookings.Where(b => !b.IsCancelled).Sum(b => b.Seats)
            })
            .FirstOrDefaultAsync();
    }

    private async Task<int> GetMovieIdAsync(int showtimeId)
    {
        return await context.Showtimes.Where(s => s.Id == showtimeId).Select(s => s.MovieId).FirstAsync();
    }
}
