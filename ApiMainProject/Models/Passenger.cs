using System.ComponentModel.DataAnnotations;

namespace ApiMainProject.Models
{
    public class Passenger
    {
        [Key]
        public int PassengerId { get; set; } //pk
        [Required]
        [MaxLength(50)]
        public string? FullName { get; set; }
        [Required]
        public string? Gender { get; set; }
        public int Age { get; set; }
        public int FlightId { get; set; } //fk
        public Flight? Flight { get; set; }
        // Navigation properties
        public ICollection<Ticket>? Tickets { get; set; }

    }
}