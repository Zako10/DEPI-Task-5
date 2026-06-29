using CinemaBookingSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public abstract class AdminControllerBase(ApplicationDbContext context) : Controller
{
    protected ApplicationDbContext Context { get; } = context;

    protected async Task LoadMovieListsAsync()
    {
        ViewBag.Categories = new SelectList(await Context.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
    }

    protected async Task LoadHallListsAsync()
    {
        ViewBag.Cinemas = new SelectList(await Context.Cinemas.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
    }

    protected async Task LoadShowtimeListsAsync()
    {
        ViewBag.Movies = new SelectList(await Context.Movies.OrderBy(m => m.Title).ToListAsync(), "Id", "Title");
        ViewBag.Halls = new SelectList(
            await Context.Halls.Include(h => h.Cinema).OrderBy(h => h.Cinema!.Name).ThenBy(h => h.Name).ToListAsync(),
            "Id",
            "Name");
    }
}
