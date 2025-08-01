using System;

namespace ProjectTitan.Domain.Entities
{
    /// <summary>
    /// Represents the quantity of a product held at a particular location.  It
    /// records the product, the location and the last time the stock level was
    /// updated.  Additional fields could include bin locations, batch numbers
    /// or cost information.
    /// </summary>
    public class InventoryRecord : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }
        public Guid LocationId { get; set; }
        public int Quantity { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}