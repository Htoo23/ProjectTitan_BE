using System;
using ProjectTitan.Domain.Entities;

namespace ProjectTitan.Application.Models
{
    /// <summary>
    /// A simple data transfer object for returning user information without
    /// exposing internal fields like the password hash.  DTOs are used to
    /// decouple the domain models from what is exposed over the wire.
    /// </summary>
    public class UserDto
    {
        public Guid Id { get; init; }
        public string UserName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public RoleType Role { get; init; }
        public string? Token { get; init; }
    }
}