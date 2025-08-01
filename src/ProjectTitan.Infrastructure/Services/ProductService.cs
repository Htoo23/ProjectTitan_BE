using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectTitan.Application.Contracts;
using ProjectTitan.Application.Interfaces;
using ProjectTitan.Application.Models;
using ProjectTitan.Domain.Entities;
using ProjectTitan.Infrastructure.Data;

namespace ProjectTitan.Infrastructure.Services
{
    /// <summary>
    /// Implements <see cref="IProductService"/> using Entity Framework Core.  It
    /// handles creation of products, assignment to categories and retrieval.
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(ApplicationDbContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
        {
            // Check that the SKU is unique
            if (await _context.Products.AnyAsync(p => p.SKU == request.SKU, cancellationToken))
            {
                throw new InvalidOperationException($"A product with SKU '{request.SKU}' already exists.");
            }

            // Ensure categories exist or create them
            var categories = new List<Category>();
            foreach (var categoryName in request.Categories.Distinct())
            {
                var category = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Name == categoryName, cancellationToken);
                if (category == null)
                {
                    category = new Category { Name = categoryName };
                    _context.Categories.Add(category);
                }
                categories.Add(category);
            }

            // Create product entity
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                SKU = request.SKU,
                Price = request.Price,
                Categories = categories
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync(cancellationToken);

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                SKU = product.SKU,
                Price = product.Price,
                Categories = product.Categories.Select(c => c.Name).ToList()
            };
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var products = await _context.Products
                .Include(p => p.Categories)
                .ToListAsync(cancellationToken);

            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                SKU = p.SKU,
                Price = p.Price,
                Categories = p.Categories.Select(c => c.Name).ToList()
            });
        }
    }
}