using System;
using System.Collections.Generic;

namespace ProjectTitan.Application.Models
{
    /// <summary>
    /// Represents a product for API responses.  It contains only the fields
    /// needed by clients.  Categories are represented by their names to avoid
    /// deep nesting.
    /// </summary>
    public class ProductDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public string SKU { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public List<string> Categories { get; init; } = new();
    }
}