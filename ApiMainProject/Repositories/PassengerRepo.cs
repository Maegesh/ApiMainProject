using ApiMainProject.Interface;
using ApiMainProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiMainProject.Repositories
{
    public class PassengerRepo : IPassenger
    {
        private readonly Context _context;  
        public PassengerRepo(Context context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Passenger>> GetPassengers()
        {
            return await _context.Passengers.Include(e=>e.Flight).ThenInclude(e=>e.Tickets).ToListAsync();
        }
        public async Task<Passenger?> GetPassengerById(int id)
        {
            var res = await _context.Passengers.Include(e => e.Flight).ThenInclude(e => e.Tickets).FirstOrDefaultAsync(p => p.PassengerId == id);
            return res;
        }
        public async Task<Passenger?> AddPassenger(Passenger passenger)
        {
            await _context.Passengers.AddAsync(passenger);
            await _context.SaveChangesAsync();
            return passenger;
        }
        public async Task<Passenger?> UpdatePassenger(int id, Passenger passenger)
        {
            var res = await _context.Passengers.FirstOrDefaultAsync(p => p.PassengerId == id);

                res.PassengerId = passenger.PassengerId;
                res.FullName = passenger.FullName;
                res.Gender = passenger.Gender;
                res.Age = passenger.Age;
                await _context.SaveChangesAsync();
            return res;
        }
        public async Task<Passenger?> DeletePassenger(int id)
        {
            var res = await _context.Passengers.FirstOrDefaultAsync(p => p.PassengerId == id);
            _context.Passengers.Remove(res);
            return res;
        }

    }
}
