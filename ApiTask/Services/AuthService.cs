using ApiTask.Models;
using ApiTask.Repository.Defination;
using ApiTask.Services.Defination;

namespace ApiTask.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> RegisterAsync(User user)
        {
            // Check if user already exists
            var existing = await _userRepository.GetUserByEmailAsync(user.Email);
            if (existing != null)
            {
                // Already registered
                return null;
            }

            // Save new user
            var created = await _userRepository.AddUserAsync(user);
            return created;
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            // Validate credentials
            return await _userRepository.ValidateUserCredentialsAsync(email, password);
        }
    }
}
