using ApiMainProject.Interface;
using ApiMainProject.Models;
using ApiMainProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiMainProject.Services
{
    public class TicketService
    {
        private readonly ITicket ticketRepo;
        public TicketService(ITicket ticketRepo)
        {
            this.ticketRepo = ticketRepo;
        }
        public async Task<IEnumerable<Ticket>> GetTicketsAsync()
        {
            return await ticketRepo.GetTickets();
        }
        public async Task<ActionResult<Ticket>?> GetTicketByIdAsync(int id)
        {
            return await ticketRepo.GetTicketById(id);
        }
        public async Task<ActionResult<Ticket>?> AddTicketAsync(Ticket ticket)
        {
            return await ticketRepo.AddTicket(ticket);
        }
        public async Task<ActionResult<Ticket>?> UpdateTicketAsync(int id, Ticket ticket)
        {
            return await ticketRepo.UpdateTicket(id, ticket);
        }
        public async Task<ActionResult<Ticket>?> DeleteTicketAsync(int id)
        {
            return await ticketRepo.DeleteTicket(id);
        }
    }
}
