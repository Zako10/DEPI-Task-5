using CinemaBookingSystem.Data;
using CinemaBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Areas.Admin.Controllers;

public class HallsController(ApplicationDbContext context) : AdminControllerBase(context)
{
    public async Task<IActionResult> Index() => View(await Context.Halls.Include(h => h.Cinema).OrderBy(h => h.Cinema!.Name).ThenBy(h => h.Name).ToListAsync());

    public async Task<IActionResult> Create()
    {
        await LoadHallListsAsync();
        return View(new Hall());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Hall hall)
    {
        if (!ModelState.IsValid)
        {
            await LoadHallListsAsync();
            return View(hall);
        }
        Context.Halls.Add(hall);
        await Context.SaveChangesAsync();
        TempData["Success"] = "Hall created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var hall = await Context.Halls.FindAsync(id);
        if (hall is null) return NotFound();
        await LoadHallListsAsync();
        return View(hall);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Hall hall)
    {
        if (id != hall.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            await LoadHallListsAsync();
            return View(hall);
        }
        Context.Update(hall);
        await Context.SaveChangesAsync();
        TempData["Success"] = "Hall updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var hall = await Context.Halls.FindAsync(id);
        if (hall is null) return NotFound();
        Context.Halls.Remove(hall);
        await Context.SaveChangesAsync();
        TempData["Success"] = "Hall deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
