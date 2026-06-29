using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.Models;

public class Hall
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 500)]
    public int Capacity { get; set; }

    [Required]
    public int CinemaId { get; set; }

    public Cinema? Cinema { get; set; }

    public ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();
}
