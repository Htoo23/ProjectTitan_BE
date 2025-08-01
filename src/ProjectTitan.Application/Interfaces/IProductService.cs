using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ProjectTitan.Application.Contracts;
using ProjectTitan.Application.Models;

namespace ProjectTitan.Application.Interfaces
{
    /// <summary>
    /// Defines operations related to product and catalog management.  Services in
    /// this interface handle business rules such as ensuring uniqueness of SKUs
    /// and assigning products to categories.
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Creates a new product with the given details.
        /// </summary>
        /// <param name="request">Product details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created product.</returns>
        Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a list of all products.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A collection of products.</returns>
        Task<IEnumerable<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}