using System.ComponentModel.DataAnnotations;

namespace ProjectTitan.Application.Contracts
{
    /// <summary>
    /// Request body for user login.  Only the username or email and password are
    /// required.  A successful login returns a JWT token in the response DTO.
    /// </summary>
    public class LoginRequest
    {
        [Required]
        public string UserNameOrEmail { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}