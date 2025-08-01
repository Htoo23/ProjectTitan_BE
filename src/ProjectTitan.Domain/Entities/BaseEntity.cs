using System;

namespace ProjectTitan.Domain.Entities
{
    /// <summary>
    /// Provides a simple base class for all aggregate roots and entities in the domain.
    /// This abstraction allows us to extend common properties such as Id and audit
    /// information (Created/Updated timestamps) in one place.  For brevity only Id
    /// is provided here.
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>
        /// The unique identifier for the entity.  Using a GUID simplifies
        /// distributed systems where IDs are generated independently.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}