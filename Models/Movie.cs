using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.Models;

public class Movie
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 400)]
    public int DurationMinutes { get; set; }

    [DataType(DataType.Date)]
    public DateOnly ReleaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [StringLength(300)]
    public string? PosterPath { get; set; }

    [Range(0, 18)]
    public int AgeRating { get; set; }

    [Required]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();
}
