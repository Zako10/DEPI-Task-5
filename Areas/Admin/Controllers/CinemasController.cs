using CinemaBookingSystem.Data;
using CinemaBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Areas.Admin.Controllers;

public class CinemasController(ApplicationDbContext context) : AdminControllerBase(context)
{
    public async Task<IActionResult> Index() => View(await Context.Cinemas.Include(c => c.Halls).OrderBy(c => c.Name).ToListAsync());

    public IActionResult Create() => View(new Cinema());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cinema cinema)
    {
        if (!ModelState.IsValid) return View(cinema);
        Context.Cinemas.Add(cinema);
        await Context.SaveChangesAsync();
        TempData["Success"] = "Cinema created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cinema = await Context.Cinemas.FindAsync(id);
        return cinema is null ? NotFound() : View(cinema);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cinema cinema)
    {
        if (id != cinema.Id) return NotFound();
        if (!ModelState.IsValid) return View(cinema);
        Context.Update(cinema);
        await Context.SaveChangesAsync();
        TempData["Success"] = "Cinema updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var cinema = await Context.Cinemas.FindAsync(id);
        if (cinema is null) return NotFound();
        Context.Cinemas.Remove(cinema);
        await Context.SaveChangesAsync();
        TempData["Success"] = "Cinema deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
