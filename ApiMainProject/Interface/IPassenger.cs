using ApiMainProject.Models;

namespace ApiMainProject.Interface
{
    public interface IPassenger
    {
        Task<IEnumerable<Passenger>> GetPassengers();   
        Task<Passenger?> GetPassengerById(int id);
        Task<Passenger?> AddPassenger(Passenger passenger);
        Task<Passenger?> UpdatePassenger(int id, Passenger passenger);
        Task<Passenger?> DeletePassenger(int id);

    }
}
