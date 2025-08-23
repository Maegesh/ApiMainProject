using ApiMainProject.Interface;
using ApiMainProject.Models;
using ApiMainProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiMainProject.Services
{
    public class UserService
    {
        private readonly IUser userrepo;
        public UserService(IUser userrepo)
        {
            this.userrepo = userrepo;
        }
        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            return await userrepo.GetUsers();
        }
        public async Task<ActionResult<User>?> GetUserByIdAsync(int id)
        {
            return await userrepo.GetUserById(id);
        }
        public async Task<ActionResult<User>?> AddUserAsync(Models.User user)
        {
            return await userrepo.AddUser(user);
        }
        public async Task<ActionResult<User>?> UpdateUserAsync(int id, Models.User user)
        {
            return await userrepo.UpdateUser(id, user);
        }
        public async Task<ActionResult<User>?> DeleteUserAsync(int id)
        {
            return await userrepo.DeleteUser(id);
        }
    }
}
