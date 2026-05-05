using InventoryTracker.Application.DTOs;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Domain.Entities;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using InventoryTracker.Application.Exceptions;



namespace InventoryTracker.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }

   
        public async Task RegisterAsync(RegisterDto dto)
        {
            if (dto == null)
                throw new BusinessException("Invalid request data", 400);

            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                throw new BusinessException("Username and password are required", 400);

            var existingUser = await _userRepo.GetByUsernameAsync(dto.Username);

            if (existingUser != null)
                throw new BusinessException("Username already exists", 400);

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var adminSecret = _config["AdminSettings:SecretCode"];
            string role = dto.AdminCode == adminSecret ? "Admin" : "Staff";

            var user = new User
            {
                Username = dto.Username,
                Password = hashedPassword,
                Role = role
            };

            try
            {
                await _userRepo.AddAsync(user);
                await _userRepo.SaveAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException("Database error while registering user", 500);
            }
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            if (dto == null)
                throw new BusinessException("Invalid request data", 400);

            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                throw new BusinessException("Username and password are required", 400);

            var user = await _userRepo.GetByUsernameAsync(dto.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                throw new BusinessException("Invalid credentials", 401);

            return GenerateToken(user);
        }

        private string GenerateToken(User user) 
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
