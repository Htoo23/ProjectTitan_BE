using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTitan.Application.Contracts;
using ProjectTitan.Application.Interfaces;
using ProjectTitan.Application.Models;

namespace ProjectTitan.Api.Controllers
{
    /// <summary>
    /// Handles user authentication and registration.  Endpoints defined here
    /// return a <see cref="UserDto"/> containing a JWT token upon success.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Registers a new user.  This endpoint is open to everyone and
        /// immediately authenticates the user by returning a JWT token.
        /// </summary>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<UserDto>> Register(RegisterRequest request, CancellationToken cancellationToken)
        {
            var result = await _userService.RegisterAsync(request, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Authenticates a user using their username or email and password.
        /// Returns a JWT token and user information upon successful login.
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<UserDto>> Login(LoginRequest request, CancellationToken cancellationToken)
        {
            var result = await _userService.LoginAsync(request, cancellationToken);
            return Ok(result);
        }
    }
}