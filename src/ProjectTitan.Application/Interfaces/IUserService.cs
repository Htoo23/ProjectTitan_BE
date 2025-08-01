using System.Threading;
using System.Threading.Tasks;
using ProjectTitan.Application.Contracts;
using ProjectTitan.Application.Models;

namespace ProjectTitan.Application.Interfaces
{
    /// <summary>
    /// Defines operations for authenticating users and managing profiles.  This
    /// abstraction allows the API layer to work against a stable contract
    /// independent of the underlying infrastructure (e.g. database or identity
    /// provider).
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Registers a new user in the system.
        /// </summary>
        /// <param name="request">Registration details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The newly created user with an authentication token.</returns>
        Task<UserDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Authenticates a user using their username/email and password.
        /// </summary>
        /// <param name="request">Login details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated user with a JWT token.</returns>
        Task<UserDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    }
}