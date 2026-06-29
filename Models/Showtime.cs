using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.Models;

public class Showtime
{
    public int Id { get; set; }

    [Required]
    public int MovieId { get; set; }

    public Movie? Movie { get; set; }

    [Required]
    public int HallId { get; set; }

    public Hall? Hall { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime StartsAt { get; set; }

    [Range(0.01, 10000)]
    [DataType(DataType.Currency)]
    public decimal TicketPrice { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
