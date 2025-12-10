using ManageEventBackend.Models;
using ManageEventBackend.Services;
using ManageEventBackend.DTOs;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System.Text.Json.Serialization;

namespace ManageEventBackend.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly MongoService _mongo;

        public AuthController(MongoService mongo)
        {
            _mongo = mongo;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
       
            var existingUser = await _mongo.Users.Find(u => u.Email == request.Email).FirstOrDefaultAsync();
            if (existingUser != null)
            {
                return StatusCode(409, new ErrorResponse("Email is already taken!", "CONFLICT"));
            }

           
            var user = new User
            {
                Username = request.Name,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = "USER",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

         
            if (!string.IsNullOrWhiteSpace(request.AdminCode) && 
                request.AdminCode.Trim().Equals("ADMIN123", StringComparison.OrdinalIgnoreCase))
            {
                user.Role = "ADMIN";
            }

            await _mongo.Users.InsertOneAsync(user);
            
            return StatusCode(201, new RegisterResponse(
                "User registered successfully",
                user.Id ?? "",
                user.Username,
                user.Email,
                user.Role
            ));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _mongo.Users.Find(u => u.Email == request.Email).FirstOrDefaultAsync();
            
            if (user == null) 
            {
                return Unauthorized(new ErrorResponse("Invalid email or password", "UNAUTHORIZED"));
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
            
            if (!isPasswordValid) 
            {
                return Unauthorized(new ErrorResponse("Invalid email or password", "UNAUTHORIZED"));
            }

            return Ok(new AuthResponse
            {
                Id = user.Id ?? "",
                Name = user.Username,
                Email = user.Email,
                Role = user.Role
            });
        }
    }

    public class LoginRequest 
    {
        [JsonPropertyName("email")]
        public string Email { get; set; } = null!;

        [JsonPropertyName("password")]
        public string Password { get; set; } = null!;
    }
}