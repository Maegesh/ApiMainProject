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
    public class TicketController : ControllerBase
    {
        private readonly TicketService _ticketService;
        public TicketController(TicketService ticketService)
        {
            _ticketService = ticketService;
        }
        [HttpGet]
        [Authorize(Roles = "User")]
        public async Task<IEnumerable<Models.Ticket>> GetTickets()
        {
            return await _ticketService.GetTicketsAsync();
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult<Models.Ticket>?> GetTicketById(int id)
        {
            return await _ticketService.GetTicketByIdAsync(id);
        }
        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<Ticket>> AddTicket([FromBody] TicketDto ticketdto)
        {
            var ticket = new Ticket
            {
                SeatNumber = ticketdto.SeatNumber,
                Price = ticketdto.Price,
                BookingDate = ticketdto.BookingDate,
                FlightId = ticketdto.FlightId,
                PassengerId = ticketdto.PassengerId
            };

            return await _ticketService.AddTicketAsync(ticket);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult<Models.Ticket>?> UpdateTicket(int id, Models.Ticket ticket)
        {
            return await _ticketService.UpdateTicketAsync(id, ticket);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult<Models.Ticket>?> DeleteTicket(int id)
        {
            return await _ticketService.DeleteTicketAsync(id);
        }
    }
}
