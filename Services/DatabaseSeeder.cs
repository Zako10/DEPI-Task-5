using CinemaBookingSystem.Data;
using CinemaBookingSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Services;

public static class DatabaseSeeder
{
    public const string AdminRole = "Admin";
    public const string CustomerRole = "Customer";
    public const string AdminEmail = "admin@cinema.local";
    public const string AdminPassword = "Admin@12345";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        await db.Database.MigrateAsync();

        foreach (var role in new[] { AdminRole, CustomerRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var admin = await userManager.FindByEmailAsync(AdminEmail);
        if (admin is null)
        {
            admin = new IdentityUser { UserName = AdminEmail, Email = AdminEmail, EmailConfirmed = true };
            await userManager.CreateAsync(admin, AdminPassword);
        }

        if (!await userManager.IsInRoleAsync(admin, AdminRole))
        {
            await userManager.AddToRoleAsync(admin, AdminRole);
        }

        if (!await db.Categories.AnyAsync())
        {
            await SeedCinemaDataAsync(db);
        }
    }

    private static async Task SeedCinemaDataAsync(ApplicationDbContext db)
    {
        var action = new Category { Name = "Action" };
        var drama = new Category { Name = "Drama" };
        var animation = new Category { Name = "Animation" };

        var movies = new List<Movie>
        {
            new()
            {
                Title = "Midnight Signal",
                Description = "A tense sci-fi thriller about a team decoding a mysterious broadcast before sunrise.",
                DurationMinutes = 132,
                ReleaseDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(-2)),
                AgeRating = 13,
                Category = action,
                PosterPath = "/uploads/posters/placeholder.svg"
            },
            new()
            {
                Title = "The Last Balcony",
                Description = "A warm drama about neighbors rebuilding an old cinema and the stories hidden inside it.",
                DurationMinutes = 118,
                ReleaseDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(-4)),
                AgeRating = 7,
                Category = drama,
                PosterPath = "/uploads/posters/placeholder.svg"
            },
            new()
            {
                Title = "Orbit Kids",
                Description = "Animated space fun with a curious crew, bright planets, and one very stubborn rocket.",
                DurationMinutes = 96,
                ReleaseDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(-1)),
                AgeRating = 0,
                Category = animation,
                PosterPath = "/uploads/posters/placeholder.svg"
            }
        };

        var downtown = new Cinema { Name = "Downtown Screens", City = "Cairo", Address = "15 Nile Avenue" };
        var plaza = new Cinema { Name = "Galaxy Plaza", City = "Giza", Address = "22 Cinema Square" };

        var halls = new List<Hall>
        {
            new() { Name = "Hall A", Capacity = 80, Cinema = downtown },
            new() { Name = "Hall B", Capacity = 55, Cinema = downtown },
            new() { Name = "IMAX", Capacity = 120, Cinema = plaza }
        };

        var today = DateTime.Today;
        var showtimes = new List<Showtime>
        {
            new() { Movie = movies[0], Hall = halls[0], StartsAt = today.AddDays(1).AddHours(19), TicketPrice = 150 },
            new() { Movie = movies[0], Hall = halls[2], StartsAt = today.AddDays(2).AddHours(21), TicketPrice = 220 },
            new() { Movie = movies[1], Hall = halls[1], StartsAt = today.AddDays(1).AddHours(18), TicketPrice = 120 },
            new() { Movie = movies[2], Hall = halls[0], StartsAt = today.AddDays(3).AddHours(16), TicketPrice = 100 }
        };

        db.AddRange(action, drama, animation);
        db.AddRange(movies);
        db.AddRange(downtown, plaza);
        db.AddRange(halls);
        db.AddRange(showtimes);
        await db.SaveChangesAsync();
    }
}
