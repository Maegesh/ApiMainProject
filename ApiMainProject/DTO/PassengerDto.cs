namespace ApiMainProject.DTO
{
    public class PassengerDto
    {
        public string? FullName { get; set; }
        public string? Gender { get; set; }
        public int Age { get; set; }
        public int FlightId { get; set; } //fk

    }
}
