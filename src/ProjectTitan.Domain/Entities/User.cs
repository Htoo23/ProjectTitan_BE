using System;

namespace ProjectTitan.Domain.Entities
{
    /// <summary>
    /// Represents a person who can authenticate and perform actions in the system.
    /// A user has a username, email, hashed password and associated role.  In
    /// production systems you might also track audit information or link to
    /// additional profile details.
    /// </summary>
    public class User : BaseEntity
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public RoleType Role { get; set; } = RoleType.Staff;
    }
}