using ApiTask.Models;
using ApiTask.Repository.Defination;
using Microsoft.EntityFrameworkCore;

namespace ApiTask.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApitaskdbContext _context;

        public UserRepository(ApitaskdbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                                 .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> AddUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> ValidateUserCredentialsAsync(string email, string password)
        {
            var user = await _context.Users
                                     .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
            return user != null;
        }
    }
}
