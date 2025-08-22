namespace ApiMainProject.DTO
{
    public class TicketDto
    {
        public string? SeatNumber { get; set; }
        public decimal Price { get; set; }
        public DateTime BookingDate { get; set; }
        public int FlightId { get; set; }
        public int PassengerId { get; set; }

    }
}   
