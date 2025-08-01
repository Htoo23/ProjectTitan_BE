using System;
using System.Collections.Generic;

namespace ProjectTitan.Domain.Entities
{
    /// <summary>
    /// Represents an item available for sale or storage in the inventory.  A
    /// product can have multiple categories, a description and price, and a SKU
    /// (stock keeping unit) code used for tracking.  In a more complete
    /// implementation you might include properties for variants, barcodes and
    /// other catalog attributes.
    /// </summary>
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string SKU { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}