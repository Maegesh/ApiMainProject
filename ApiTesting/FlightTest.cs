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
    internal class FlightTest
    {
        private Mock<IFlight> mockrepo;
        private FlightService flightService;

        [SetUp]
        public void Setup()
        {
            mockrepo = new Mock<IFlight>();
            flightService = new FlightService(mockrepo.Object);
        }
        [Test]

        public async Task GetFlightsAsync_ReturnsListOfFlights()
        {
            // Arrange
            var flights = new List<Flight>
            {
                new Flight { FlightId = 1, FlightNumber = "FL1", Airline = "AirlineA" },
                new Flight { FlightId = 2, FlightNumber = "FL2", Airline = "AirlineB" }
            };
            mockrepo.Setup(repo => repo.GetFlights()).ReturnsAsync(flights);
            // Act
            var result = await flightService.GetFlightsAsync();
            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count());
            Assert.AreEqual("FL1", result.First().FlightNumber);
        }
        [Test]
        public async Task GetFlightByIdAsync_ExistingId_ReturnsFlight()
        {
            var flights = new Flight { FlightId = 1, FlightNumber = "FL1", Airline = "AirlineA" };
            mockrepo.Setup(repo => repo.GetFlightById(1)).ReturnsAsync(flights);
            var result = await flightService.GetFlightByIdAsync(1);
            Assert.IsNotNull(result);
            Assert.AreEqual("FL1", result.Value.FlightNumber);
        }
        [Test]
        public async Task AddFlightAsync_ValidFlight_ReturnsAddedFlight()
        {
            var flight = new Flight { FlightId = 3, FlightNumber = "FL3", Airline = "AirlineC" };
            mockrepo.Setup(repo => repo.AddFlight(flight)).ReturnsAsync(flight);
            var result = await flightService.AddFlightAsync(flight);
            Assert.IsNotNull(result);
            Assert.AreEqual("FL3", result.Value.FlightNumber);
        }
        [Test]
        public async Task UpdateFlightAsync_ExistingId_ReturnsUpdatedFlight()
        {
            var flight = new Flight { FlightId = 1, FlightNumber = "FL1-Updated", Airline = "AirlineAupdated" };
            mockrepo.Setup(repo => repo.UpdateFlight(1, flight)).ReturnsAsync(flight);
            var result = await flightService.UpdateFlightAsync(1, flight);
            Assert.IsNotNull(result);
            Assert.AreEqual("FL1-Updated", result.Value.FlightNumber);
        }
        [Test]
        public async Task DeleteFlightAsync_ExistingId_ReturnsDeletedFlight()
        {
            var flight = new Flight { FlightId = 1, FlightNumber = "FL1", Airline = "AirlineA" };
            mockrepo.Setup(repo => repo.DeleteFlight(1)).ReturnsAsync(flight);
            var result = await flightService.DeleteFlightAsync(1);
            Assert.IsNotNull(result);
            Assert.AreEqual("FL1", result.Value.FlightNumber);
        }   
    }
}
