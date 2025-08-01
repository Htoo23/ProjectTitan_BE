using System;

namespace ProjectTitan.Domain.Entities
{
    /// <summary>
    /// Supported roles within the system.  These correlate to the RBAC design
    /// described in the project specification (Administrator, Manager, Staff).
    /// </summary>
    public enum RoleType
    {
        Administrator = 1,
        Manager = 2,
        Staff = 3
    }

    /// <summary>
    /// Represents a role which can be associated with one or more users.  Using a
    /// separate entity makes it easy to expand the role model (e.g. custom roles
    /// or additional metadata) without changing the enumeration.
    /// </summary>
    public class Role : BaseEntity
    {
        public RoleType Name { get; set; }
    }
}