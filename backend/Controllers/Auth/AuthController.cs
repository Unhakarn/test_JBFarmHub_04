using Jbfarmhubbend.DTOs.Requests.Auth;
using Jbfarmhubbend.DTOs.Responses.Auth;
using Jbfarmhubbend.Models.Auth;
using Jbfarmhubbend.Services.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Jbfarmhubbend.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            var response = await _authService.LoginAsync(request);
            if (response == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            return Ok(response);
        }

        // Temporary endpoint to create the first admin
        [HttpPost("register-admin")]
        public async Task<ActionResult<User>> RegisterAdmin(LoginRequest request)
        {
            var user = new User
            {
                Username = request.Username,
                Email = "admin@jbfarm.com",
                FirstName = "System",
                LastName = "Admin",
                IsActive = true
            };

            var createdUser = await _authService.RegisterAsync(user, request.Password);
            if (createdUser == null)
            {
                return BadRequest("Username already exists.");
            }

            return Ok(createdUser);
        }
    }
}
