using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaBookingSystem.Models.ViewModels;

public class MovieFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Duration (minutes)")]
    [Range(1, 400)]
    public int DurationMinutes { get; set; } = 120;

    [DataType(DataType.Date)]
    public DateOnly ReleaseDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Age rating")]
    [Range(0, 18)]
    public int AgeRating { get; set; }

    [Display(Name = "Category")]
    [Required]
    public int CategoryId { get; set; }

    public string? ExistingPosterPath { get; set; }

    [Display(Name = "Poster")]
    public IFormFile? Poster { get; set; }

    public IEnumerable<SelectListItem> Categories { get; set; } = [];
}
