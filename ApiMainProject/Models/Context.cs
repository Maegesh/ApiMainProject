using Microsoft.EntityFrameworkCore;

namespace ApiMainProject.Models
{
    public class Context : DbContext
    {
        public Context() { }

        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Flight> Flights { get; set; }
        public DbSet<Passenger> Passengers { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=MAGPC;Database=flight;integrated security=true;trustserversecurity=true");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // PASSENGER → FLIGHT
            modelBuilder.Entity<Passenger>()
                .HasOne(p => p.Flight)
                .WithMany(f => f.Passengers)
                .HasForeignKey(p => p.FlightId)
                .OnDelete(DeleteBehavior.Restrict);

            // TICKET → PASSENGER
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Passenger)
                .WithMany(p => p.Tickets) // assuming you add this to the model
                .HasForeignKey(t => t.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            // TICKET → FLIGHT
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Flight)
                .WithMany(f => f.Tickets)
                .HasForeignKey(t => t.FlightId)
                .OnDelete(DeleteBehavior.Restrict);


            // SEED DATA
            modelBuilder.Entity<Flight>().HasData(
                new Flight
                {
                    FlightId = 1,
                    FlightNumber = "FL1",
                    Airline = "AI1",
                    Origin = "Chennai",
                    Destination = "Bangalore",
                    DepartureTime = new DateTime(2025, 10, 1, 10, 0, 0),
                    ArrivalTime = new DateTime(2025, 10, 1, 12, 0, 0)
                },
                new Flight
                {
                    FlightId = 2,
                    FlightNumber = "FL2",
                    Airline = "AI2",
                    Origin = "Bangalore",
                    Destination = "Delhi",
                    DepartureTime = new DateTime(2025, 10, 1, 14, 0, 0),
                    ArrivalTime = new DateTime(2025, 10, 1, 16, 0, 0)
                });

            modelBuilder.Entity<Passenger>().HasData(
                new Passenger
                {
                    PassengerId = 1,
                    FullName = "Maggi",
                    Gender = "Male",
                    Age = 22,
                    FlightId = 1
                },
                new Passenger
                {
                    PassengerId = 2,
                    FullName = "Divya",
                    Gender = "Female",
                    Age = 25,
                    FlightId = 2
                });

            modelBuilder.Entity<Ticket>().HasData(
                new Ticket
                {
                    TicketId = 1,
                    PassengerId = 1,
                    FlightId = 1,
                    SeatNumber = "12A",
                    Price = 4500,
                    BookingDate = new DateTime(2025, 9, 15)
                },
                new Ticket
                {
                    TicketId = 2,
                    PassengerId = 2,
                    FlightId = 2,
                    SeatNumber = "14B",
                    Price = 5500,
                    BookingDate = new DateTime(2025, 9, 16)
                });

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    UserName = "admin",
                    Email = "admin@123",
                    Password = "admin123",
                    Role = "Admin"
                },
                new User
                {
                    UserId = 2,
                    UserName = "passenger",
                    Email = "pass@123",
                    Password = "passenger123",
                    Role = "User"
                });
        }

    }
}
