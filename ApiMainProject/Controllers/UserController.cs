using ApiMainProject.Models;
using ApiMainProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiMainProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        public UserController(UserService userService)
        {
            _userService = userService;
        }
        [HttpGet]

        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _userService.GetUsersAsync();
        }
        [HttpGet("{id}")]
        
        public async Task<ActionResult<User>?> GetUserById(int id)
        {
            return await _userService.GetUserByIdAsync(id);
        }
        [HttpPost]
    
        public async Task<ActionResult<User>?> AddUser(User user)
        {
            return await _userService.AddUserAsync(user);
        }
        [HttpPut("{id}")]
      
        public async Task<ActionResult<User>?> UpdateUser(int id, User user)
        {
            return await _userService.UpdateUserAsync(id, user);
        }
        [HttpDelete("{id}")]
    
        public async Task<ActionResult<User>?> DeleteUser(int id)
        {
            return await _userService.DeleteUserAsync(id);
        }
    }
}
