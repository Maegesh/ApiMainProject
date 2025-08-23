using ApiMainProject.Interface;
using ApiMainProject.Models;
using ApiMainProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiMainProject.Services
{
    public class PassengerService
    {
        private readonly IPassenger passengerRepo;
        public PassengerService(IPassenger passengerRepo)
        {
            this.passengerRepo = passengerRepo;
        }
        public async Task<IEnumerable<Passenger>> GetPassengersAsync()
        {
            return await passengerRepo.GetPassengers();
        }
        public async Task<ActionResult<Passenger>?> GetPassengerByIdAsync(int id)
        {
            return await passengerRepo.GetPassengerById(id);
        }
        public async Task<ActionResult<Passenger>?> AddPassengerAsync(Passenger passenger)
        {
            return await passengerRepo.AddPassenger(passenger);
        }
        public async Task<ActionResult<Passenger>?> UpdatePassengerAsync(int id, Passenger passenger)
        {
            return await passengerRepo.UpdatePassenger(id, passenger);
        }
        public async Task<ActionResult<Passenger>?> DeletePassengerAsync(int id)
        {
            return await passengerRepo.DeletePassenger(id);
        }
    }
}
