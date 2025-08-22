using ApiMainProject.Interface;
using ApiMainProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiMainProject.Repositories
{
    public class FlightRepo : IFlight
    {
        private readonly Context _context;  

        public FlightRepo(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Flight>> GetFlights()
        {
            return await _context.Flights.Include(e=>e.Passengers).ThenInclude(e=>e.Tickets).ToListAsync();
        }

        public async Task<ActionResult<Flight?>> GetFlightById(int id)
        {
            var res = await _context.Flights.Include(e => e.Passengers).ThenInclude(e => e.Tickets).FirstOrDefaultAsync(f => f.FlightId == id);
            return res;
        }

        public async Task<ActionResult<Flight?>> AddFlight(Flight flight)
        {
            await _context.Flights.AddAsync(flight);
            await _context.SaveChangesAsync();
                   return flight;
        }

        public async Task<ActionResult<Flight?>> UpdateFlight(int id, Flight flight)
        {
            var res = await _context.Flights.FirstOrDefaultAsync(f => f.FlightId == id);
            res.FlightId = flight.FlightId;
            res.FlightNumber = flight.FlightNumber;
            res.Airline = flight.Airline;
            res.Origin = flight.Origin;
            res.Destination = flight.Destination;
            res.DepartureTime = flight.DepartureTime;
            res.ArrivalTime = flight.ArrivalTime;
            return res;
        }

        public async Task<ActionResult<Flight>> DeleteFlight(int id)
        {
            var res = await _context.Flights.FirstOrDefaultAsync(f=> f.FlightId == id);
            _context.Flights.Remove(res);
            return res;

        }
    }
}
