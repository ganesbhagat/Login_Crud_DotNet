using ApiTask.Models;

namespace ApiTask.Repository.Defination
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User> AddUserAsync(User user);
        Task<bool> ValidateUserCredentialsAsync(string email, string password);
    }
}
