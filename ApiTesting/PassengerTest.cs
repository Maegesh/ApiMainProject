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
    internal class PassengerTest
    {
        private Mock<IPassenger> mockrepo;
        private PassengerService passengerService;

        [SetUp]
        public void Setup()
        {
            mockrepo = new Mock<IPassenger>();
            passengerService = new PassengerService(mockrepo.Object);
        }
        [Test]
        public async Task GetPassengersAsync_ReturnsAllPassengers()
        {
            
            var passengers = new List<Passenger>
            {
                new Passenger { PassengerId = 1, FullName = "Maggi", Gender = "Male" },
                new Passenger { PassengerId = 2, FullName = "Lee", Gender = "Male" }
            };
            mockrepo.Setup(repo => repo.GetPassengers()).ReturnsAsync(passengers);
          
            var result = await passengerService.GetPassengersAsync();
      
            Assert.AreEqual(2, result.Count());
            Assert.AreEqual("Maggi", result.First().FullName);
        }
        [Test]
        public async Task GetPassengerByIdAsync_ReturnsPassenger()
        {
     
            var passenger = new Passenger { PassengerId = 1, FullName = "Lee", Gender = "Male" };
            mockrepo.Setup(repo => repo.GetPassengerById(1)).ReturnsAsync(passenger);

            var result = await passengerService.GetPassengerByIdAsync(1);
            Assert.IsNotNull(result);
            Assert.AreEqual("Lee", result.Value.FullName);
        }
        [Test]
        public async Task AddPassenger_ReturnsAddedPassenger()
        {
   
            var passenger = new Passenger { PassengerId = 3, FullName = "Chan", Gender = "Male" };
            mockrepo.Setup(repo => repo.AddPassenger(passenger)).ReturnsAsync(passenger);

            var result = await passengerService.AddPassengerAsync(passenger);
    
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Value.PassengerId);
            Assert.AreEqual("Chan", result.Value.FullName);
        }

        [Test]
        public async Task UpdatePassenger_ReturnsUpdatedPassenger()
        {
  
            var passenger = new Passenger { PassengerId = 1, FullName = "Lithesh", Gender = "Male" };
            mockrepo.Setup(repo => repo.UpdatePassenger(1, passenger)).ReturnsAsync(passenger);

            var result = await passengerService.UpdatePassengerAsync(1, passenger);

            Assert.IsNotNull(result);
            Assert.AreEqual("Lithesh", result.Value.FullName);
        }
        [Test]

        public async Task DeletePassenger_ReturnsDeletedPassenger()
        {

            var passenger = new Passenger { PassengerId = 1, FullName = "Lee", Gender = "Male" };
            mockrepo.Setup(repo => repo.DeletePassenger(1)).ReturnsAsync(passenger);

            var result = await passengerService.DeletePassengerAsync(1);
            Assert.IsNotNull(result);
            Assert.AreEqual("Lee", result.Value.FullName);
        }
    }
}
