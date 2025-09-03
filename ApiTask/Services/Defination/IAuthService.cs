using ApiTask.Models;

namespace ApiTask.Services.Defination
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(User user);
        Task<bool> LoginAsync(string email, string password);
    }
}
