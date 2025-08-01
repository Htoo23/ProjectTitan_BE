using System.Threading.Tasks;
using ProjectTitan.Domain.Entities;

namespace ProjectTitan.Application.Interfaces
{
    /// <summary>
    /// Abstraction for generating JSON Web Tokens (JWT) for authenticated users.
    /// Implementations reside in the infrastructure layer and encapsulate the
    /// signing key and token generation logic.
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Generates a signed JWT for the specified user.
        /// </summary>
        /// <param name="user">The user to generate a token for.</param>
        /// <returns>The signed JWT token string.</returns>
        Task<string> GenerateTokenAsync(User user);
    }
}