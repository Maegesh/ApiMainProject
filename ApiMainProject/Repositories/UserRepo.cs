using ApiMainProject.Interface;
using ApiMainProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiMainProject.Repositories
{
    public class UserRepo : IUser
    {
        private readonly Context _context;
        public UserRepo(Context context)
        {
            _context = context;
        }
        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }
        public async Task<User?> GetUserById(int id)
        {
            var res = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
            return res;
        }
        public async Task<User?> AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<User?> UpdateUser(int id, User user)
        {
            var res = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);


            res.UserId = user.UserId;
            res.UserName = user.UserName;
            res.Email = user.Email;
            res.Password = user.Password;
            res.Role = user.Role;
            await _context.SaveChangesAsync();
            return res;
        }
        public async Task<User?> DeleteUser(int id)
        {
            var res = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
            if (res != null)
            {
                _context.Users.Remove(res);
                await _context.SaveChangesAsync();
            }
            return res;

        }
    }
}
