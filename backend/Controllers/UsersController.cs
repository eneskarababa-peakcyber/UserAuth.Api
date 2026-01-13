using Microsoft.AspNetCore.Mvc;
using UserAuth.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization; // For [Authorize] attribute
using UserAuth.Api.Models;
using BCrypt.Net; // For password hashing when adding user
using UserAuth.Api.DTOs; // For UserRegistrationDto

namespace UserAuth.Api.Controllers
{
    [Authorize] // All endpoints in this controller require authentication
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users.Select(u => new { u.Id, u.Username }).ToListAsync();
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] UserRegistrationDto request)
        {
            // Check if username already exists
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return BadRequest("Username already exists.");
            }

            // Hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // Create new user
            var user = new User
            {
                Username = request.Username,
                PasswordHash = passwordHash
            };

            // Add to database and save changes
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Return success response
            return StatusCode(201, "User added successfully.");
        }
    }
}
