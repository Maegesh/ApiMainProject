using ApiMainProject.Interface;
using ApiMainProject.Models;
using ApiMainProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiMainProject.Services
{
    public class FlightService
    {
        private readonly IFlight flightrepo;

        public FlightService(IFlight flightrepo)
        {
            this.flightrepo = flightrepo;
        }

        public async Task<IEnumerable<Flight>> GetFlightsAsync()
        {
            return await flightrepo.GetFlights();
        }
        public async Task<ActionResult<Flight>?> GetFlightByIdAsync(int id)
        {
            return await flightrepo.GetFlightById(id);
        }
        public async Task<ActionResult<Flight>?> AddFlightAsync(Flight flight)
        {
            return await flightrepo.AddFlight(flight);
        }
        public async Task<ActionResult<Flight>?> UpdateFlightAsync(int id, Flight flight)
        {
            return await flightrepo.UpdateFlight(id, flight);
        }
        public async Task<ActionResult<Flight>?> DeleteFlightAsync(int id)
        {
            return await flightrepo.DeleteFlight(id);
        }
    }
}
