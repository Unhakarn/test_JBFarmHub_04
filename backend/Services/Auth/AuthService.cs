using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Jbfarmhubbend.Database;
using Jbfarmhubbend.DTOs.Requests.Auth;
using Jbfarmhubbend.DTOs.Responses.Auth;
using Jbfarmhubbend.Models.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Jbfarmhubbend.Services.Auth
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task<User?> RegisterAsync(User user, string password); // Simple register for admin seeding
    }

    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            // 1. Find User
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return null; // Invalid credentials
            }

            if (!user.IsActive) return null; // Locked user

            // 2. Generate Token
            var token = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            // 3. Save Refresh Token (Optional for now, but good practice)
            // await SaveRefreshToken(user.Id, refreshToken); 

            return new LoginResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresIn = 2147483647, // Max int (~68 years) for dev convenience
                User = new UserInfoResponse
                {
                    Id = user.Id,
                    Username = user.Username,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList()
                }
            };
        }

        public async Task<User?> RegisterAsync(User user, string password)
        {
            if (await _context.Users.AnyAsync(u => u.Username == user.Username))
                return null;

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            user.CreatedDate = DateTime.UtcNow;
            
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["Secret"] ?? "SuperSecretKey12345678901234567890"; // Fallback for dev

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("name", $"{user.FirstName} {user.LastName}")
            };

            // Add Roles
            foreach (var userRole in user.UserRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
            }

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"] ?? "JBFarmHUB",
                audience: jwtSettings["Audience"] ?? "JBFarmHUB_Client",
                claims: claims,
                expires: DateTime.Now.AddYears(99), // Expire in 99 years
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            // Simple random string
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        }
    }
}
