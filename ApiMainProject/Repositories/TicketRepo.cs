using ApiMainProject.Interface;
using ApiMainProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiMainProject.Repositories
{
    public class TicketRepo : ITicket
    {
        private readonly Context _context;

        public TicketRepo(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ticket>> GetTickets()
        {
            return await _context.Tickets.ToListAsync();
        }

        public async Task<Ticket?> GetTicketById(int id)
        {
            return await _context.Tickets.FirstOrDefaultAsync(t => t.TicketId == id);
        }

        public async Task<Ticket?> AddTicket(Ticket ticket)
        {
            await _context.Tickets.AddAsync(ticket);
            await _context.SaveChangesAsync();
            return ticket;
        }

        public async Task<Ticket?> UpdateTicket(int id, Ticket ticket)
        {
            var res = await _context.Tickets.FirstOrDefaultAsync(t => t.TicketId == id);
            res.TicketId = ticket.TicketId;
            res.SeatNumber = ticket.SeatNumber;
            res.Price = ticket.Price;
            res.BookingDate = ticket.BookingDate;
            return res;
        }

        public async Task<Ticket?> DeleteTicket(int id)
        {
            var res = await _context.Tickets.FirstOrDefaultAsync(t => t.TicketId == id);
            _context.Tickets.Remove(res);
            await _context.SaveChangesAsync();
            return res;
        }

     }
}
