using System;
using System.Collections.Generic;

namespace ProjectTitan.Domain.Entities
{
    /// <summary>
    /// Represents a product category or subcategory.  Categories can be nested via
    /// the ParentCategoryId property, enabling hierarchical catalog structures.
    /// </summary>
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public Guid? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }
        public ICollection<Category> Children { get; set; } = new List<Category>();
    }
}