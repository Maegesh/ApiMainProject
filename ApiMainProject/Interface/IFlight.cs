using ApiMainProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiMainProject.Interface
{
    public interface IFlight
    {
        Task <IEnumerable<Flight>> GetFlights();
        Task<ActionResult<Flight?>> GetFlightById(int id);
        Task<ActionResult<Flight?>> AddFlight(Flight flight);
        Task<ActionResult<Flight?>> UpdateFlight(int id, Flight flight);
        Task<ActionResult<Flight>> DeleteFlight(int id);

    }
}
