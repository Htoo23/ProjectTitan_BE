using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjectTitan.Application.Contracts
{
    /// <summary>
    /// Request for creating or updating a product.  Includes the basic fields
    /// necessary for product catalog management.
    /// </summary>
    public class CreateProductRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string SKU { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        /// <summary>
        /// Names of categories to assign the product to.  If a category does
        /// not exist it will be created.
        /// </summary>
        public List<string> Categories { get; set; } = new();
    }
}