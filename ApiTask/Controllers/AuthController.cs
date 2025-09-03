using ApiTask.Dtos;
using ApiTask.Helpers;
using ApiTask.Models;
using ApiTask.Repository.Defination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiTask.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtTokenHelper _jwtHelper;

        public AuthController(IUserRepository userRepository, JwtTokenHelper jwtHelper)
        {
            _userRepository = userRepository;
            _jwtHelper = jwtHelper;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _userRepository.GetUserByEmailAsync(dto.Email);
            if (existing != null)
                return BadRequest("Email already registered.");

            var user = await _userRepository.AddUserAsync(new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password  // NOTE: Plain text per your requirement (not recommended)
            });

            return Ok(new { message = "User registered successfully", user.UserId });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userRepository.GetUserByEmailAsync(dto.Email);
            if (user == null || user.Password != dto.Password)
                return Unauthorized("Invalid email or password.");

            var token = _jwtHelper.GenerateToken(user);

            return Ok(new
            {
                token,
                user = new
                {
                    user.UserId,
                    user.Name,
                    user.Email
                }
            });
        }
    }
}
