using CinemaBookingSystem.Data;
using CinemaBookingSystem.Models;
using CinemaBookingSystem.Models.ViewModels;
using CinemaBookingSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Areas.Admin.Controllers;

public class MoviesController(ApplicationDbContext context, PosterStorageService posterStorage) : AdminControllerBase(context)
{
    public async Task<IActionResult> Index()
    {
        return View(await Context.Movies.Include(m => m.Category).OrderBy(m => m.Title).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadMovieListsAsync();
        return View(new MovieFormViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovieFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadMovieListsAsync();
            return View(model);
        }

        try
        {
            var posterPath = await posterStorage.SaveAsync(model.Poster);
            Context.Movies.Add(new Movie
            {
                Title = model.Title,
                Description = model.Description,
                DurationMinutes = model.DurationMinutes,
                ReleaseDate = model.ReleaseDate,
                AgeRating = model.AgeRating,
                CategoryId = model.CategoryId,
                PosterPath = posterPath ?? "/uploads/posters/placeholder.svg"
            });
            await Context.SaveChangesAsync();
            TempData["Success"] = "Movie created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.Poster), ex.Message);
            await LoadMovieListsAsync();
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var movie = await Context.Movies.FindAsync(id);
        if (movie is null) return NotFound();
        await LoadMovieListsAsync();
        return View(new MovieFormViewModel
        {
            Id = movie.Id,
            Title = movie.Title,
            Description = movie.Description,
            DurationMinutes = movie.DurationMinutes,
            ReleaseDate = movie.ReleaseDate,
            AgeRating = movie.AgeRating,
            CategoryId = movie.CategoryId,
            ExistingPosterPath = movie.PosterPath
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MovieFormViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            await LoadMovieListsAsync();
            return View(model);
        }

        var movie = await Context.Movies.FindAsync(id);
        if (movie is null) return NotFound();

        try
        {
            movie.Title = model.Title;
            movie.Description = model.Description;
            movie.DurationMinutes = model.DurationMinutes;
            movie.ReleaseDate = model.ReleaseDate;
            movie.AgeRating = model.AgeRating;
            movie.CategoryId = model.CategoryId;
            movie.PosterPath = await posterStorage.SaveAsync(model.Poster) ?? movie.PosterPath;
            await Context.SaveChangesAsync();
            TempData["Success"] = "Movie updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.Poster), ex.Message);
            await LoadMovieListsAsync();
            return View(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await Context.Movies.FindAsync(id);
        if (movie is null) return NotFound();
        Context.Movies.Remove(movie);
        await Context.SaveChangesAsync();
        TempData["Success"] = "Movie deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
