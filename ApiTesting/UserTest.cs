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
    internal class UserTest
    {
        private Mock<IUser> mockrepo;
        private UserService userService;

        [SetUp]
        public void Setup()
        {
            mockrepo = new Mock<IUser>();
            userService = new UserService(mockrepo.Object);
        }
        [Test]
        public async Task GetUsersAsync_ReturnsAllUsers()
        {

            var users = new List<User>
            {
                new User { UserId = 1, UserName = "User1", Email = "user1@gmail.com" },
                new User { UserId = 2, UserName = "User2", Email = "user2@gmail.com" }
            };
            mockrepo.Setup(repo => repo.GetUsers()).ReturnsAsync(users);
            var result = await userService.GetUsersAsync();
            Assert.AreEqual(2, result.Count());
            Assert.AreEqual("User1", result.First().UserName);
        }
        [Test]
        public async Task GetUserByIdAsync_ReturnsUser()
        {
            var user = new User { UserId = 1, UserName = "User1", Email = "user1@gmail.com" };
            mockrepo.Setup(repo => repo.GetUserById(1)).ReturnsAsync(user);
            var result = await userService.GetUserByIdAsync(1);
            Assert.IsNotNull(result);
            Assert.AreEqual("User1", result.Value.UserName);
        }
        [Test]
        public async Task AddUserAsync_AddsUser()
        {
            var user = new User { UserId = 3, UserName = "User3", Email = "user3@gmail.com" };
            mockrepo.Setup(repo => repo.AddUser(user)).ReturnsAsync(user);
            var result = await userService.AddUserAsync(user);
            Assert.IsNotNull(result);
            Assert.AreEqual("User3", result.Value.UserName);
        }
        [Test]
        public async Task UpdateUserAsync_UpdatesUser()
        {
            var user = new User { UserId = 1, UserName = "User1-Updated", Email = "user1up@gmail.com" };
            mockrepo.Setup(repo => repo.UpdateUser(1, user)).ReturnsAsync(user);
            var result = await userService.UpdateUserAsync(1, user);
            Assert.IsNotNull(result);
            Assert.AreEqual("User1-Updated", result.Value.UserName);
        }
        [Test]
        public async Task DeleteUserAsync_DeletesUser()
        {
            var user = new User { UserId = 1, UserName = "User1", Email = "User1@gmail.com" };
            mockrepo.Setup(repo => repo.DeleteUser(1)).ReturnsAsync(user);
            var result = await userService.DeleteUserAsync(1);
            Assert.IsNotNull(result);
            Assert.AreEqual("User1", result.Value.UserName);
        }
    }
}
