using ApiMainProject.DTO;
using ApiMainProject.Models;
using ApiMainProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace ApiMainProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightController : ControllerBase
    {
        private readonly FlightService _flightService;

        public FlightController(FlightService flightService)
        {
            _flightService = flightService;
        }


        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IEnumerable<Flight>> GetFlights()
        {
            return await _flightService.GetFlightsAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<Flight>?> GetFlightById(int id)
        {
            return await _flightService.GetFlightByIdAsync(id);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Flight>> AddFlight([FromBody] FlightDto flightDto)
        {
            var flight = new Flight
            {
                FlightNumber = flightDto.FlightNumber,
                Airline = flightDto.Airline,
                Origin = flightDto.Origin,
                Destination = flightDto.Destination,
                DepartureTime = flightDto.DepartureTime,
                ArrivalTime = flightDto.ArrivalTime
            };

            return await _flightService.AddFlightAsync(flight);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Flight>?> UpdateFlight(int id, Flight flight)
        {
            return await _flightService.UpdateFlightAsync(id, flight);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Flight>?> DeleteFlight(int id)
        {
            return await _flightService.DeleteFlightAsync(id);
        }
    }
}
