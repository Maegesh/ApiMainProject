using System.ComponentModel.DataAnnotations;

namespace ApiMainProject.Models
{
    public class Flight
    {
        [Key]
        public int FlightId { get; set; } //pk
        [Required]
        [MaxLength(10)]
        public string? FlightNumber { get; set; }

        [Required]
        [MaxLength(10)]
        public string? Airline { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Origin { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Destination { get; set; }
        public DateTime  DepartureTime{ get; set; }
        public DateTime ArrivalTime { get; set; }

        // Navigation properties
        public ICollection<Passenger>? Passengers { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
    