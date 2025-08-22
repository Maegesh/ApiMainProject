using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiMainProject.Models
{
    public class Ticket
    {
        [Key]
        public int TicketId { get; set; } //pk

        public int PassengerId { get; set; } //fk

        [Required]
        public int FlightId { get; set; } //fk

        [Required]
        [MaxLength(10)]
        public string? SeatNumber { get; set; }
        public decimal Price { get; set; }
        public DateTime BookingDate { get; set; }

        //Navigation
        [ForeignKey("PassengerId")]
        [JsonIgnore]
        public Passenger? Passenger { get; set; }
        [ForeignKey("FlightId")]
        [JsonIgnore]
        public Flight? Flight { get; set; }

    }
}
