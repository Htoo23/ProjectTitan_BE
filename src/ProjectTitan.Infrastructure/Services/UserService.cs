using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectTitan.Application.Contracts;
using ProjectTitan.Application.Interfaces;
using ProjectTitan.Application.Models;
using ProjectTitan.Domain.Entities;
using ProjectTitan.Infrastructure.Data;

namespace ProjectTitan.Infrastructure.Services
{
    /// <summary>
    /// Implements the <see cref="IUserService"/> contract using Entity Framework
    /// Core for persistence and <see cref="ITokenService"/> for JWT generation.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly ILogger<UserService> _logger;

        public UserService(ApplicationDbContext context, ITokenService tokenService, ILogger<UserService> logger)
        {
            _context = context;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<UserDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
        {
            // Ensure username and email are unique
            if (await _context.Users.AnyAsync(u => u.UserName == request.UserName, cancellationToken))
            {
                throw new InvalidOperationException($"Username '{request.UserName}' is already taken.");
            }
            if (await _context.Users.AnyAsync(u => u.Email == request.Email, cancellationToken))
            {
                throw new InvalidOperationException($"Email '{request.Email}' is already in use.");
            }

            // Create the user entity
            var user = new User
            {
                UserName = request.UserName,
                Email = request.Email,
                PasswordHash = HashPassword(request.Password),
                Role = request.Role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            // Generate JWT token
            var token = await _tokenService.GenerateTokenAsync(user);

            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role,
                Token = token
            };
        }

        public async Task<UserDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == request.UserNameOrEmail || u.Email == request.UserNameOrEmail,
                    cancellationToken);
            if (user == null)
            {
                throw new InvalidOperationException("Invalid credentials.");
            }
            if (!VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new InvalidOperationException("Invalid credentials.");
            }
            var token = await _tokenService.GenerateTokenAsync(user);
            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role,
                Token = token
            };
        }

        // Simple SHA256 hashing.  In a real application you should use a proper
        // password hashing algorithm such as BCrypt or PBKDF2 with a salt.  This
        // is provided for illustrative purposes only.
        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            var hash = HashPassword(password);
            return hash == storedHash;
        }
    }
}