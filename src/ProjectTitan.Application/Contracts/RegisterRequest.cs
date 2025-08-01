using System.ComponentModel.DataAnnotations;
using ProjectTitan.Domain.Entities;

namespace ProjectTitan.Application.Contracts
{
    /// <summary>
    /// Request body for registering a new user.  Includes basic validation
    /// attributes.  Additional fields (first name, last name, etc.) can be
    /// introduced as needed.
    /// </summary>
    public class RegisterRequest
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// The role of the user being registered.  Defaults to Staff when not
        /// specified.
        /// </summary>
        public RoleType Role { get; set; } = RoleType.Staff;
    }
}