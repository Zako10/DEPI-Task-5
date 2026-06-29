using CinemaBookingSystem.Data;
using CinemaBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Areas.Admin.Controllers;

public class ShowtimesController(ApplicationDbContext context) : AdminControllerBase(context)
{
    public async Task<IActionResult> Index()
    {
        return View(await Context.Showtimes
            .Include(s => s.Movie)
            .Include(s => s.Hall)!.ThenInclude(h => h.Cinema)
            .OrderBy(s => s.StartsAt)
            .ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadShowtimeListsAsync();
        return View(new Showtime { StartsAt = DateTime.Today.AddDays(1).AddHours(18), TicketPrice = 100 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Showtime showtime)
    {
        if (!ModelState.IsValid)
        {
            await LoadShowtimeListsAsync();
            return View(showtime);
        }
        Context.Showtimes.Add(showtime);
        await Context.SaveChangesAsync();
        TempData["Success"] = "Showtime created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var showtime = await Context.Showtimes.FindAsync(id);
        if (showtime is null) return NotFound();
        await LoadShowtimeListsAsync();
        return View(showtime);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Showtime showtime)
    {
        if (id != showtime.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            await LoadShowtimeListsAsync();
            return View(showtime);
        }
        Context.Update(showtime);
        await Context.SaveChangesAsync();
        TempData["Success"] = "Showtime updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var showtime = await Context.Showtimes.FindAsync(id);
        if (showtime is null) return NotFound();
        Context.Showtimes.Remove(showtime);
        await Context.SaveChangesAsync();
        TempData["Success"] = "Showtime deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
