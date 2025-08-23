using ApiMainProject.Interface;
using ApiMainProject.Models;
using ApiMainProject.Repositories;
using ApiMainProject.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiTesting
{
    internal class TicketTest
    {
        private Mock <ITicket> mockrepo;
        private TicketService ticketService;

        [SetUp]
        public void Setup()
        {
            mockrepo = new Mock<ITicket>();
            ticketService = new TicketService(mockrepo.Object);
        }
        [Test]
        public async Task GetTicketsAsync_ReturnsAllTickets()
        {
            var tickets = new List<Ticket>
            {
                new Ticket { TicketId = 1, SeatNumber = "A1", Price = 100 },
                new Ticket { TicketId = 2, SeatNumber = "A2", Price = 150 }
            };
            mockrepo.Setup(repo => repo.GetTickets()).ReturnsAsync(tickets);

            var result = await ticketService.GetTicketsAsync();
  
            Assert.AreEqual(2, result.Count());
            Assert.AreEqual("A1", result.First().SeatNumber);

        }
        [Test]
        public async Task GetTicketsByIdAsync_ExistingTicket_ReturnAllticket()
        {
            var ticket = new Ticket { TicketId = 1, SeatNumber = "A1", Price = 100 };
            mockrepo.Setup(repo => repo.GetTicketById(1)).ReturnsAsync(ticket);
            var result = await ticketService.GetTicketByIdAsync(1);
            Assert.NotNull(result);
            Assert.AreEqual("A1", result.Value.SeatNumber);
        }
        [Test]
        public async Task AddTicketAsync_ValidTicket_ReturnsAddedTicket()
        {
            var ticket = new Ticket { TicketId = 3, SeatNumber = "A3", Price = 200 };
            mockrepo.Setup(repo => repo.AddTicket(ticket)).ReturnsAsync(ticket);
            var result = await ticketService.AddTicketAsync(ticket);
            Assert.NotNull(result);
            Assert.AreEqual("A3", result.Value.SeatNumber);
        }
        [Test]
        public async Task UpdateTicketAsync_ExistingTicket_ReturnUpdatedTicket()
        {
            var ticket = new Ticket { TicketId = 1,SeatNumber = "A1-Updated", Price = 250};
            mockrepo.Setup(repo=>repo.UpdateTicket(1,ticket)).ReturnsAsync(ticket);
            var result = await ticketService.UpdateTicketAsync(1,ticket);
            Assert.NotNull(result);
            Assert.AreEqual("A1-Updated", result.Value.SeatNumber);
        }
        [Test]
        public async Task DeleteTicketAsync_ExistingTicket_ReturnDeletedTicket()
        {
            var ticket = new Ticket { TicketId = 1, SeatNumber = "A1", Price = 100 };
            mockrepo.Setup(repo => repo.DeleteTicket(1)).ReturnsAsync(ticket);
            var result = await ticketService.DeleteTicketAsync(1);
            Assert.NotNull(result);
            Assert.AreEqual("A1", result.Value.SeatNumber);
            Assert.IsFalse(result.Equals(ticket));
        }
    }
}
