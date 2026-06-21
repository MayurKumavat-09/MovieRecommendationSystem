using Microsoft.AspNetCore.Mvc;
using MovieRecommendationAPI.DTOs;
using MovieRecommendationAPI.Helpers;
using MovieRecommendationAPI.Models;
using MovieRecommendationAPI.Repositories;
using MovieRecommendationAPI.Services;

namespace MovieRecommendationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtService _jwtService;

        public AuthController(
            IUserRepository userRepository,
            JwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var existingUser =
                await _userRepository.GetUserByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                return BadRequest(new
                {
                    message = "Email already exists"
                });
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = PasswordHasher.HashPassword(dto.Password)
            };

            await _userRepository.AddUserAsync(user);
            await _userRepository.SaveChangesAsync();

            return Ok(new
            {
                message = "Registration successful"
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user =
                await _userRepository.GetUserByEmailAsync(dto.Email);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email"
                });
            }

            bool validPassword =
                PasswordHasher.VerifyPassword(
                    dto.Password,
                    user.PasswordHash);

            if (!validPassword)
            {
                return Unauthorized(new
                {
                    message = "Invalid password"
                });
            }

            string token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token = token,
                name = user.Name,
                email = user.Email,
                message = "Login successful"
            });
        }
    }
}