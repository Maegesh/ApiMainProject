using ApiMainProject.Models;

namespace ApiMainProject.Interface
{
    public interface ITicket
    {
        Task<IEnumerable<Ticket>> GetTickets();
        Task<Ticket?> GetTicketById(int id);
        Task<Ticket?> AddTicket(Ticket ticket);
        Task<Ticket?> UpdateTicket(int id, Ticket ticket);
        Task<Ticket?> DeleteTicket(int id);

    }
}
