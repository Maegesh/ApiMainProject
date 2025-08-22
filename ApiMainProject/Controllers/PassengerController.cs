using ApiMainProject.DTO;
using ApiMainProject.Models;
using ApiMainProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiMainProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassengerController : ControllerBase
    {
        private readonly PassengerService passaengerService;

        public PassengerController(PassengerService passaengerService)
        {
            this.passaengerService = passaengerService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IEnumerable<Passenger>> GetPassengers()
        {
            return await passaengerService.GetPassengersAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Passenger>?> GetPassengerById(int id)
        {
            return await passaengerService.GetPassengerByIdAsync(id);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Passenger>?> AddPassenger([FromBody] PassengerDto passengerDto)
        {
            var passenger = new Passenger
            {
                FullName = passengerDto.FullName,
                Gender = passengerDto.Gender,
                Age = passengerDto.Age,
                FlightId = passengerDto.FlightId
            }; 
            return await passaengerService.AddPassengerAsync(passenger);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Passenger>?> UpdatePassenger(int id,Passenger passenger)
        {
            return await passaengerService.UpdatePassengerAsync(id, passenger);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Passenger>?> DeletePassenger(int id)
        {
            return await passaengerService.DeletePassengerAsync(id);

        }
    }
}
